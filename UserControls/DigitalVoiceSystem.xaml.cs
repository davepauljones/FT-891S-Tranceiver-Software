using CWDecoder;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using static YAESU_FT_891_Front_End.MyStructs;
using System.Windows.Media;

namespace YAESU_FT_891_Front_End
{
    /// <summary>
    /// Interaction logic for MorseCode.xaml
    /// </summary>
    public struct TransportButtons
    {
        public const int AddToSequencerListView = 0;
        public const int RemoveRecordVoice = 2;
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
        CH5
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
        public TimeSpan RecordingTimeSpan { get; set; }

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        public CWDecoderEngine decoder;

        private readonly DispatcherTimer uiTelemetryTimer;
        private double latestPower;
        private bool hasPendingPower;
        private CWDecoderDiagnostic latestDiagnostic;
        private bool hasPendingDiagnostic;

        private List<DigitalVoiceSystemClass> SequencePickerList = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="3s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH1, RecordTransscript="CQ CQ THIS IS G7UIV", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH2, RecordTransscript="CQ DX CQ DX QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH3, RecordTransscript="G7UIV LISTENING QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH4, RecordTransscript="CQ CQ G7UIV LISTENING", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH5, RecordTransscript="G7UIV CALLING CQ PHONETIC", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="4s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(4) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTransscript="5s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(5) }
        };
        private List<DigitalVoiceSystemClass> SequencePlayerList = new List<DigitalVoiceSystemClass>();
        public DigitalVoiceSystem()
        {
            InitializeComponent();

            uiTelemetryTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(60)
            };
            uiTelemetryTimer.Tick += UiTelemetryTimer_Tick;
            uiTelemetryTimer.Start();

            Init_DVS();
        }

        private void Init_DVS()
        {
            SequencePickerListView.Items.Clear();

            foreach (DigitalVoiceSystemClass newItem in SequencePickerList)
            {
                CreateSequencePickerListViewItem(SequencePickerListView, newItem);
            }
        }

        

        private void Decoder_SignalPowerUpdated(object sender, double power)
        {
            latestPower = power;
            Volatile.Write(ref hasPendingPower, true);
        }

        private void Decoder_DiagnosticUpdated(object sender, CWDecoderDiagnostic diag)
        {
            latestDiagnostic = diag;
            Volatile.Write(ref hasPendingDiagnostic, true);
        }

        private void UiTelemetryTimer_Tick(object sender, EventArgs e)
        {
           
        }

        private void CreateSequencePickerListViewItem(ListView listView, DigitalVoiceSystemClass newItem)
        {
            var rowPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Height = 24,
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

        public void ButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case TransportButtons.AddToSequencerListView:
                    if (SequencePickerListView.SelectedIndex != -1)
                    {
                        var newItem = new DigitalVoiceSystemClass
                        {
                            ChannelSlot = SequencePickerList[SequencePickerListView.SelectedIndex].ChannelSlot,
                            RecordTransscript = SequencePickerList[SequencePickerListView.SelectedIndex].RecordTransscript,
                            RecordingTimeSpan = SequencePickerList[SequencePickerListView.SelectedIndex].RecordingTimeSpan
                        };

                        CreateSequencePickerListViewItem(SequencerPlayerListView, newItem);
                    }
                    break;
                case TransportButtons.RemoveRecordVoice:

                    break;
            }

            //if (decoder.IsRunning)
            //{
            //    decoder.Stop();
            //}
            //else
            //{
                
            //    decoder.Start();
            //}
        }

        private void DvsButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void DvsTransportButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            ButtonSelection(Convert.ToByte(switchValue));
        }

        private void SequencerListView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void RecordVoiceListView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }
    }
}