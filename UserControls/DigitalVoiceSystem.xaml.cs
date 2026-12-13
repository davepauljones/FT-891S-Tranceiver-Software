using CWDecoder;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using static System.Windows.Forms.AxHost;
using static YAESU_FT_891_Front_End.MyStructs;

namespace YAESU_FT_891_Front_End
{
    /// <summary>
    /// Interaction logic for MorseCode.xaml
    /// </summary>
    public struct SequencerPickerButtons
    {
        public const int PlayCH1 = 0;
        public const int PlayCH2 = 1;
        public const int PlayCH3 = 2;
        public const int PlayCH4 = 3;
        public const int PlayCH5 = 4;
    }
    public struct SequencerPlayerButtons
    {
        public const int PlayBackSpeedFactor = 0;
        public const int RemoveSelectedSequence = 1;
        public const int RemoveAllSequences = 2;
        public const int PlayStopSequence = 3;
        public const int PlayLoop = 4;
    }
    public struct SequencerFunctionButtons
    {
        public const int ToggleRecordLocked = 0;
        public const int ToggleRecordToSdCard = 1;
        public const int AddToSequencerListView = 3;
    }
    public enum ActiveStates
    {
        Idle,
        Playing,
        Recording
    }
    public enum SequenceTypes
    {
        VoiceRecording,
        PauseTimeSpan
    }
    public enum ChannelSlots
    {
        TS0,
        CH1,
        CH2,
        CH3,
        CH4,
        CH5,
        SD1,
        SD2,
        SD3,
        SD4,
        SD5
    }
    public enum RecordStates
    {
        Stopped,
        RecordingCh1,
        RecordingCh2,
        RecordingCh3,
        RecordingCh4,
        RecordingCh5
    }
    public enum PlaybackStates
    {
        Stopped,
        PlayingCh1,
        PlayingCh2,
        PlayingCh3,
        PlayingCh4,
        PlayingCh5
    }
    public enum LoadMessage
    {
        DVS_RecordingStop,
        DVS_CH1_RecordingStartStop,
        DVS_CH2_RecordingStartStop,
        DVS_CH3_RecordingStartStop,
        DVS_CH4_RecordingStartStop,
        DVS_CH5_RecordingStartStop
    }
    public enum PlayBack
    {
        DVS_PlaybackStop,
        DVS_CH1_PlaybackStart,
        DVS_CH2_PlaybackStart,
        DVS_CH3_PlaybackStart,
        DVS_CH4_PlaybackStart,
        DVS_CH5_PlaybackStart
    }
    public class DigitalVoiceSystemClass
    {
        public SequenceTypes SequenceType { get; set; }
        public ChannelSlots ChannelSlot { get; set; }
        public String RecordTransscript { get; set; }
        public TimeSpan RecordingTimeSpan { get; set; } = TimeSpan.Zero;
        public ActiveStates ActiveStatus { get; set; } = ActiveStates.Idle;

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        public CWDecoderEngine decoder;

        private readonly DispatcherTimer uiTelemetryTimer;
        private double latestPower;
        private bool hasPendingPower;
        private CWDecoderDiagnostic latestDiagnostic;
        private bool hasPendingDiagnostic;

        private List<DigitalVoiceSystemClass> SequencerPickerList = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH1, RecordTransscript="CQ CQ THIS IS G7UIV", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH2, RecordTransscript="CQ DX CQ DX QRZ", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH3, RecordTransscript="G7UIV LISTENING QRZ", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH4, RecordTransscript="CQ CQ G7UIV LISTENING", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH5, RecordTransscript="G7UIV CALLING CQ PHONETIC", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="1s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(1) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="2s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="3s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="4s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(4) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="5s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(5) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD1, RecordTransscript="CQ CQ THIS IS G7UIV", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD2, RecordTransscript="CQ DX CQ DX QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD3, RecordTransscript="G7UIV LISTENING QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD4, RecordTransscript="CQ CQ G7UIV LISTENING", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD5, RecordTransscript="G7UIV CALLING CQ PHONETIC", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
        };
        private List<DigitalVoiceSystemClass> SequencerPlayerList = new List<DigitalVoiceSystemClass>();
        public DigitalVoiceSystem()
        {
            InitializeComponent();

            //uiTelemetryTimer = new DispatcherTimer(DispatcherPriority.Background)
            //{
            //    Interval = TimeSpan.FromMilliseconds(60)
            //};
            //uiTelemetryTimer.Tick += UiTelemetryTimer_Tick;
            //uiTelemetryTimer.Start();

            Init_DVS();
        }

        private void Init_DVS()
        {
            SequencerPickerListView.Items.Clear();

            foreach (DigitalVoiceSystemClass newItem in SequencerPickerList)
            {
                CreateSequencePickerListViewItem(SequencerPickerListView, newItem);
            }
        }

        private void UiTelemetryTimer_Tick(object sender, EventArgs e)
        {

        }

        public void SequencerPickerButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerPickerButtons.PlayCH1:
                    HandlePlayChannelButton(SequencerPickerButtons.PlayCH1, ChannelSlots.CH1);
                    break;
                case SequencerPickerButtons.PlayCH2:
                    HandlePlayChannelButton(SequencerPickerButtons.PlayCH2, ChannelSlots.CH2);
                    break;
                case SequencerPickerButtons.PlayCH3:
                    HandlePlayChannelButton(SequencerPickerButtons.PlayCH3, ChannelSlots.CH3);
                    break;
                case SequencerPickerButtons.PlayCH4:
                    HandlePlayChannelButton(SequencerPickerButtons.PlayCH4, ChannelSlots.CH4);
                    break;
                case SequencerPickerButtons.PlayCH5:
                    HandlePlayChannelButton(SequencerPickerButtons.PlayCH5, ChannelSlots.CH5);
                    break;
            }
        }

        private void HandlePlayChannelButton(byte button, ChannelSlots slot)
        {
            int index = (int)slot - 1;
            var channel = SequencerPickerList[index];

            if (channel.ActiveStatus == ActiveStates.Idle)
            {
                if (channel.RecordingTimeSpan == TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.Recording);
                }
                else
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.Playing);
                }
            }
            else if (channel.ActiveStatus == ActiveStates.Playing)
            {
                if (channel.RecordingTimeSpan != TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.Idle);
                }
            }
            else if (channel.ActiveStatus == ActiveStates.Recording)
            {
                SetSequencerPickerButtonSelection(button, ActiveStates.Idle);
            }
        }
        public void SetSequencerPickerButtonSelection(byte button, ActiveStates activeState)
        {
            switch (button)
            {
                case SequencerPickerButtons.PlayCH1:
                    ApplyChannelState(ChannelSlots.CH1, activeState, SequencePickerPlayButton1FontAwesome);
                    break;
                case SequencerPickerButtons.PlayCH2:
                    ApplyChannelState(ChannelSlots.CH2, activeState, SequencePickerPlayButton2FontAwesome);
                    break;
                case SequencerPickerButtons.PlayCH3:
                    ApplyChannelState(ChannelSlots.CH3, activeState, SequencePickerPlayButton3FontAwesome);
                    break;
                case SequencerPickerButtons.PlayCH4:
                    ApplyChannelState(ChannelSlots.CH4, activeState, SequencePickerPlayButton4FontAwesome);
                    break;
                case SequencerPickerButtons.PlayCH5:
                    ApplyChannelState(ChannelSlots.CH5, activeState, SequencePickerPlayButton5FontAwesome);
                    break;
            }
        }

        private void ApplyChannelState(ChannelSlots slot, ActiveStates activeState, FontAwesome.WPF.FontAwesome iconControl)
        {
            var channel = SequencerPickerList[(int)slot];
            channel.ActiveStatus = activeState;

            switch (activeState)
            {
                case ActiveStates.Idle:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                    iconControl.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    break;
                case ActiveStates.Playing:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                    iconControl.Foreground = new SolidColorBrush(Colors.Red);
                    break;
                case ActiveStates.Recording:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Circle;
                    iconControl.Foreground = new SolidColorBrush(Colors.Red);
                    break;
            }
        }
        bool PlaySequenceActive = false;
        bool PlayLoopActive = false;
        public void SequencerPlayerButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerPlayerButtons.PlayBackSpeedFactor:
                    
                    break;
                case SequencerPlayerButtons.RemoveSelectedSequence:
                    if (SequencerPlayerListView.SelectedIndex != -1)
                    {
                        SequencerPlayerList.RemoveAt(SequencerPlayerListView.SelectedIndex);
                        SequencerPlayerListView.Items.RemoveAt(SequencerPlayerListView.SelectedIndex);
                    }
                    break;
                case SequencerPlayerButtons.RemoveAllSequences:
                    SequencerPlayerListView.Items.Clear();
                    SequencerPlayerList.Clear();
                    break;
                case SequencerPlayerButtons.PlayStopSequence:
                    //if (dispatcherTimer.IsEnabled)
                    //{
                    //    dispatcherTimer.Stop();
                    //    mainWindow.PlayStopButtonIconFontAwesome.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                    //    mainWindow.PlayStopButtonBorder.ToolTip = "Start Scanning The QMB";
                    //}
                    //else
                    //{
                    //    dispatcherTimer.Start();
                    //    mainWindow.PlayStopButtonIconFontAwesome.Icon = FontAwesome.WPF.FontAwesomeIcon.Pause;
                    //    mainWindow.PlayStopButtonBorder.ToolTip = "Pause Scanning The QMB";
                    //}
                    if (!(PlaySequenceActive))
                    {
                        PlaySequenceActive = true;
                        PlayStopButtonIconFontAwesome.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                        PlayStopButtonIconFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                    }
                    else
                    {
                        PlaySequenceActive = false;
                        PlayStopButtonIconFontAwesome.Icon = FontAwesome.WPF.FontAwesomeIcon.Pause;
                        PlayStopButtonIconFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    }
                    break;
                case SequencerPlayerButtons.PlayLoop:
                    if (!(PlayLoopActive))
                    {
                        PlayLoopActive = true;
                        PlayLoopButtonIconFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                    }
                    else
                    {
                        PlayLoopActive = false;
                        PlayLoopButtonIconFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    }
                    break;
            }
        }
        bool RecordLocked = false;
        bool RecordSdCard = false;
        public void SequencerFunctionButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerFunctionButtons.ToggleRecordLocked:
                    if (!(RecordLocked))
                    {
                        RecordLocked = true;
                        RecordLockedTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                    }
                    else
                    {
                        RecordLocked = false;
                        RecordLockedTextBlock.Foreground = new SolidColorBrush(Colors.White);
                    }
                    SequencerPickerList[(int)ChannelSlots.CH1].RecordingTimeSpan = TimeSpan.FromSeconds(3);
                    break;
                case SequencerFunctionButtons.ToggleRecordToSdCard:
                    if (!(RecordSdCard))
                    {
                        RecordSdCard = true;
                        RecordSdCardTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                    }
                    else
                    {
                        RecordSdCard = false;
                        RecordSdCardTextBlock.Foreground = new SolidColorBrush(Colors.White);
                    }
                    break;
                case SequencerFunctionButtons.AddToSequencerListView:
                    if (SequencerPickerListView.SelectedIndex != -1)
                    {
                        var newItem = new DigitalVoiceSystemClass
                        {
                            ChannelSlot = SequencerPickerList[SequencerPickerListView.SelectedIndex].ChannelSlot,
                            RecordTransscript = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTransscript,
                            RecordingTimeSpan = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan
                        };

                        CreateSequencePickerListViewItem(SequencerPlayerListView, newItem);
                        SequencerPlayerList.Add(newItem);
                    }
                    break;
            }
        }

        private void SequencerPickerButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            SequencerPickerButtonSelection(Convert.ToByte(switchValue));
        }

        private void SequencerPlayerButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            SequencerPlayerButtonSelection(Convert.ToByte(switchValue));
        }

        private void SequencerFunctionButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            SequencerFunctionButtonSelection(Convert.ToByte(switchValue));
        }

        private void SequencerPlayerListView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void CreateSequencePickerListViewItem(ListView listView, DigitalVoiceSystemClass newItem)
        {
            var rowPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Height = 18,
                Tag = newItem
            };

            var borderBrush = new SolidColorBrush(Colors.Gray);

            Border channelSlotBorder = CreateCellBorder(
                CreateValueLabel(newItem.ChannelSlot),
                width: 36,
                thickness: new Thickness(1),
                borderBrush: borderBrush);

            Border recordedTranscriptBorder = CreateCellBorder(
                CreateValueLabel(newItem.RecordTransscript),
                width: 176,
                thickness: new Thickness(0, 1, 1, 1), // avoids double vertical line next to first cell
                borderBrush: borderBrush);

            Border recordingTimeSpanBorder = CreateCellBorder(
                CreateValueLabel(newItem.RecordingTimeSpan.Seconds),
                width: 36,
                thickness: new Thickness(0, 1, 1, 1),
                borderBrush: borderBrush);

            rowPanel.Children.Add(channelSlotBorder);
            rowPanel.Children.Add(recordedTranscriptBorder);
            rowPanel.Children.Add(recordingTimeSpanBorder);

            listView.Items.Add(rowPanel);
        }

        private static Label CreateValueLabel(object content) => new Label
        {
            Content = content,
            Foreground = new SolidColorBrush(Colors.White),
            Padding = new Thickness(4, 0, 4, 0),
            VerticalContentAlignment = VerticalAlignment.Center
        };

        private static Border CreateCellBorder(UIElement child, double width, Thickness thickness, Brush borderBrush) => new Border
        {
            Child = child,
            Width = width,
            BorderBrush = borderBrush,
            BorderThickness = thickness
        };
    }
}