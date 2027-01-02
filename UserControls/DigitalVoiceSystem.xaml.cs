using CWDecoder;
using FT891S_CatControl;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Threading;
using System.Threading.Tasks;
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
        public const int AddToSequencerListView = 0;
        public const int EditTransscript = 1;
        public const int EditDuration = 2;
        public const int Spare2 = 3;
        public const int Spare3 = 4;
    }
    public struct SequencerPlayerButtons
    {
        public const int RandomisePauseTime = 0;
        public const int RemoveSelectedSequence = 1;
        public const int RemoveAllSequences = 2;
        public const int PlayStopSequence = 3;
        public const int PlayLoop = 4;
    }
    public struct SequencerFunctionButtons
    {
        public const int PlayRecordCH1 = 0;
        public const int PlayRecordCH2 = 1;
        public const int PlayRecordCH3 = 2;
        public const int PlayRecordCH4 = 3;
        public const int PlayRecordCH5 = 4;
        public const int PlayRecordSD1 = 5;
        public const int PlayRecordSD2 = 6;
        public const int PlayRecordSD3 = 7;
        public const int PlayRecordSD4 = 8;
        public const int PlayRecordSD5 = 9;
        public const int ToggleOverWriteRecordings = 10;
        public const int ToggleEnableTX = 11;
        public const int ResetAllToDefault = 12;
    }
    public enum EnableDisableStates
    {
        Disabled,
        Enabled
    }
    public enum ActiveStates
    {
        IdlePlay,
        Playing,
        IdleRecord,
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
    public enum PlaySlots
    {
        PS0,
        PS1,
        PS2,
        PS3,
        PS4,
        PS5,
        PS6,
        PS7,
        PS8,
        PS9,
        Empty
    }
    public enum RecordingStates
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
    public enum PlaybackSlotStatus
    {
        Unknown,
        EmptyOrNoResponse,
        HasRecording
    }
    public class DigitalVoiceSystemClass
    {
        public SequenceTypes SequenceType { get; set; }
        public ChannelSlots ChannelSlot { get; set; }
        public String RecordTranscript { get; set; }
        public TimeSpan RecordingTimeSpan { get; set; } = TimeSpan.Zero;
        public DateTime LastPlayingDateTime { get; set; } = DateTime.MinValue;
        public ActiveStates ActiveStatus { get; set; } = ActiveStates.IdleRecord;

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        DispatcherTimer SequencePlayerDispatcherTimer;

        private MainWindow mainWindow;
        private int SequencePlayerCurrentIndex = -1;

        private List<DigitalVoiceSystemClass> SequencerPickerList = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH1, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH2, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH3, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH4, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH5, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="1s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(1) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="2s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="3s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="4s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(4) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.TS0, RecordTranscript="5s Time Span", RecordingTimeSpan=TimeSpan.FromSeconds(5) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD1, RecordTranscript="CQ CQ THIS IS G7UIV", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD2, RecordTranscript="CQ DX CQ DX QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD3, RecordTranscript="G7UIV LISTENING QRZ", RecordingTimeSpan=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD4, RecordTranscript="CQ CQ G7UIV LISTENING", RecordingTimeSpan=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.SD5, RecordTranscript="G7UIV CALLING CQ PHONETIC", RecordingTimeSpan=TimeSpan.FromSeconds(3) }
        };
        private List<DigitalVoiceSystemClass> SequencerPlayerList = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS0, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS1, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS2, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS3, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS4, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS5, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS6, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS7, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS8, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=(ChannelSlots)PlaySlots.PS9, RecordTranscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero }
        };
        public DigitalVoiceSystem()
        {
            InitializeComponent();

            Init_SequencePlayerDispatcherTimer();
        }

        private void Init_SequencePlayerDispatcherTimer()
        {
            SequencePlayerDispatcherTimer = new DispatcherTimer { Interval = new TimeSpan(0, 0, 0, 1) };
            SequencePlayerDispatcherTimer.Tick += OnSequencePlayerDispatcherTimer;

            SequencePlayerDispatcherTimer.Stop();
        }
        private void OnSequencePlayerDispatcherTimer(object sender, EventArgs e)
        {
            Console.WriteLine("Dispatcher Timer Has Run!");
            ActivateAndScheduleCurrentSequencePlayerItem();
        }

        private static readonly Random _random = new Random();
        private static readonly object _randomLock = new object();
        private async void ActivateAndScheduleCurrentSequencePlayerItem()
        {
            if (SequencerPlayerList == null || SequencePlayerCurrentIndex < 0 || SequencePlayerCurrentIndex >= SequencerPlayerList.Count)
            {
                if (PlayLoopActive)
                {
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                    SequencePlayerDispatcherTimer.Stop();
                    SequencePlayerDispatcherTimer.Interval = TimeSpan.FromSeconds(1);
                    SequencePlayerDispatcherTimer.Start();

                    PlayStopButtonBorder.ToolTip = "Pause Sequence Player";
                    PlayStopButtonIconFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                    mainWindow.PlaySequenceBorder.Opacity = 1;
                }
                else
                {
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}

                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                    SequencePlayerDispatcherTimer.Stop();

                    PlayStopButtonBorder.ToolTip = "Start Sequence Player";
                    PlayStopButtonIconFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    mainWindow.PlaySequenceBorder.Opacity = 0.2;
                }

                SequencePlayerCurrentIndex = 0;

                return;
            }

            var current = SequencerPlayerList[SequencePlayerCurrentIndex];

            SequencerPlayerListView.SelectedIndex = SequencePlayerCurrentIndex;

            if (SequencerPlayerListView.SelectedItem != null)
            {
                SequencerPlayerListView.UpdateLayout();
                SequencerPlayerListView.ScrollIntoView(SequencerPlayerListView.SelectedItem);
            }

            //ItemActivated?.Invoke(current);

            // Guard against non-positive durations
            var delay = current.RecordingTimeSpan <= TimeSpan.Zero
                            ? TimeSpan.FromMilliseconds(1)
                            : current.RecordingTimeSpan;

            if (RandomisePauseTimeActive && current.ChannelSlot == ChannelSlots.TS0)
            {
                //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                //{
                //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                //}

                const double jitter = 0.25;
                double sample;
                lock (_randomLock)
                {
                    sample = _random.NextDouble(); // [0.0, 1.0)
                }

                double multiplier = 1.0 + (sample * 2.0 - 1.0) * jitter; // [0.75, 1.25]
                delay = TimeSpan.FromTicks((long)(delay.Ticks * multiplier));

                // Optional: keep a minimum floor so you don't end up with 0 ticks
                if (delay < TimeSpan.FromMilliseconds(1))
                    delay = TimeSpan.FromMilliseconds(1);

                RandomPauseTimeTextBlock.Text = $"{delay.TotalSeconds:F2}s";
            }
            else
            {
                RandomPauseTimeTextBlock.Text = "None";
            }

            SequencePlayerDispatcherTimer.Stop();
            SequencePlayerDispatcherTimer.Interval = delay;
            SequencePlayerDispatcherTimer.Start();

            Console.WriteLine("ActivateAndScheduleCurrentSequencePlayerItem");
            Console.Write("CHANNEL SLOT ");
            Console.Write(current.ChannelSlot.ToString());
            Console.Write(", Transcript = ");
            Console.Write(current.RecordTranscript  );
            Console.Write(", RecordingTimeSpan = ");
            Console.WriteLine(current.RecordingTimeSpan);

            await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);

            //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
            //{
            //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
            //}

            switch (current.ChannelSlot)
            {
                case ChannelSlots.CH1:
                    //Go ahead & Play
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH1_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    break;
                case ChannelSlots.CH2:
                    //Go ahead & Play
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH2_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    break;
                case ChannelSlots.CH3:
                    //Go ahead & Play
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH3_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    break;
                case ChannelSlots.CH4:
                    //Go ahead & Play
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH4_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    break;
                case ChannelSlots.CH5:
                    //Go ahead & Play
                    //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                    //{
                    //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                    //}
                    await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH5_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    break;
            }

            SequencePlayerCurrentIndex++;
        }
        public void SetMainWindow(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;

            LoadSavedSequencerPickerList();

            LoadSavedSequencerPlayerList();

            Init_DVS();
        }

        private void LoadSavedSequencerPickerList()
        {
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1] = FT891S_CatManager.currentRadioState.DVS_CH1_Definition;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2] = FT891S_CatManager.currentRadioState.DVS_CH2_Definition;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3] = FT891S_CatManager.currentRadioState.DVS_CH3_Definition;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4] = FT891S_CatManager.currentRadioState.DVS_CH4_Definition;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5] = FT891S_CatManager.currentRadioState.DVS_CH5_Definition;

            //overwrite the slot to fixed value CH1 etc
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ChannelSlot = ChannelSlots.CH1;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ChannelSlot = ChannelSlots.CH2;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ChannelSlot = ChannelSlots.CH3;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ChannelSlot = ChannelSlots.CH4;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ChannelSlot = ChannelSlots.CH5;
            //overwrite the slot to fixed value CH1 etc
        }
        private void LoadSavedSequencerPlayerList()
        {
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS0_Definition, PlaySlots.PS0);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS1_Definition, PlaySlots.PS1);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS2_Definition, PlaySlots.PS2);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS3_Definition, PlaySlots.PS3);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS4_Definition, PlaySlots.PS4);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS5_Definition, PlaySlots.PS5);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS6_Definition, PlaySlots.PS6);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS7_Definition, PlaySlots.PS7);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS8_Definition, PlaySlots.PS8);
            LoadSafelySequenceList(SequencerPlayerList, FT891S_CatManager.currentRadioState.DVS_Play_POS9_Definition, PlaySlots.PS9);
        }
        private void LoadSafelySequenceList(List<DigitalVoiceSystemClass> sourceList, DigitalVoiceSystemClass inspectedDVS, PlaySlots playSlot)
        {
            if (inspectedDVS != null)
            {
                if (inspectedDVS.ChannelSlot >= (ChannelSlots)PlaySlots.PS0 && inspectedDVS.ChannelSlot <= (ChannelSlots)PlaySlots.Empty)
                    sourceList[(int)playSlot].ChannelSlot = inspectedDVS.ChannelSlot;
                else
                {
                    sourceList[(int)playSlot].ChannelSlot = (ChannelSlots)PlaySlots.Empty;
                }

                if (inspectedDVS.RecordingTimeSpan > TimeSpan.Zero)
                {
                    sourceList[(int)playSlot].RecordingTimeSpan = inspectedDVS.RecordingTimeSpan;
                }

                if (!string.IsNullOrWhiteSpace(inspectedDVS.RecordTranscript))
                {
                    sourceList[(int)playSlot].RecordTranscript = inspectedDVS.RecordTranscript;
                }

                if (inspectedDVS.LastPlayingDateTime != DateTime.MinValue)
                {
                    sourceList[(int)playSlot].LastPlayingDateTime = inspectedDVS.LastPlayingDateTime;
                }

                sourceList[(int)playSlot].ActiveStatus = inspectedDVS.ActiveStatus;
            }
        }
        
        private void Init_DVS()
        {
            RefreshSequencePickerListView();

            RefreshSequencePlayerListView();

            Init_PlayButtons();
        }
        private void Init_PlayButtons()
        {
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH1, ChannelSlots.CH1);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH2, ChannelSlots.CH2);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH3, ChannelSlots.CH3);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH4, ChannelSlots.CH4);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH5, ChannelSlots.CH5);

            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordSD1, ChannelSlots.SD1);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordSD2, ChannelSlots.SD2);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordSD3, ChannelSlots.SD3);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordSD4, ChannelSlots.SD4);
            HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordSD5, ChannelSlots.SD5);
        }

        private void RefreshSequencePickerListView()
        {
            SequencerPickerListView.Items.Clear();

            foreach (DigitalVoiceSystemClass newItem in SequencerPickerList)
            {
                CreateSequenceListViewItem(SequencerPickerListView, newItem);
            }
        }
        private void RefreshSequencePlayerListView()
        {
            SequencerPlayerListView.Items.Clear();

            foreach (DigitalVoiceSystemClass newItem in SequencerPlayerList)
            {
                CreateSequenceListViewItem(SequencerPlayerListView, newItem);
            }
        }
        private void EmptySequencePlayerSelectedItem(int selectedIndex)
        {
            SequencerPlayerList[selectedIndex].ChannelSlot = ChannelSlots.TS0;
            SequencerPlayerList[selectedIndex].RecordTranscript = "EMPTY";
            SequencerPlayerList[selectedIndex].RecordingTimeSpan = TimeSpan.Zero;
            SequencerPlayerList[selectedIndex].ActiveStatus = ActiveStates.IdleRecord;

            UpdateDVSPlayDefinitions((PlaySlots)selectedIndex);
        }
        private void EmptySequencePlayerList()
        {
            int index = 0;

            foreach (DigitalVoiceSystemClass item in SequencerPlayerList)
            {
                EmptySequencePlayerSelectedItem(index);

                index++;
            }
        }

        public async Task<bool> CheckPlaybackSlotAsync(PlayBack startCmd, PlayBack stopCmd, string expectedStatus, CancellationToken cancellationToken = default)
        {
            var cat = mainWindow._catManager;

            await cat.SendCatCommandAsync(
                "PB",
                new object[] { 0, (int)startCmd },
                cat.OutGoingDataLoopDelay);

            await Task.Delay(120, cancellationToken);

            await cat.SendCatCommandAsync("PB", "0", cat.OutGoingDataLoopDelay);

            await Task.Delay(60, cancellationToken);

            // Swap this for the real property/field on CatManager (e.g. LastResponse, PbStatus, etc.)
            string rawStatus = string.Empty;
            string normalized = rawStatus.Trim().TrimEnd(';');

            bool isPlaying = normalized.Equals(expectedStatus, StringComparison.OrdinalIgnoreCase);

            await cat.SendCatCommandAsync("PB", new object[] { 0, (int)stopCmd }, cat.OutGoingDataLoopDelay);

            return isPlaying;
        }

        private void UpdateDVSPlayDefinitions(PlaySlots ps)
        {
            switch(ps)
            {
                case PlaySlots.PS0:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS0_Definition = SequencerPlayerList[(int)PlaySlots.PS0];
                    break;
                case PlaySlots.PS1:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS1_Definition = SequencerPlayerList[(int)PlaySlots.PS1];
                    break;
                case PlaySlots.PS2:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS2_Definition = SequencerPlayerList[(int)PlaySlots.PS2];
                    break;
                case PlaySlots.PS3:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS3_Definition = SequencerPlayerList[(int)PlaySlots.PS3];
                    break;
                case PlaySlots.PS4:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS4_Definition = SequencerPlayerList[(int)PlaySlots.PS4];
                    break;
                case PlaySlots.PS5:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS5_Definition = SequencerPlayerList[(int)PlaySlots.PS5];
                    break;
                case PlaySlots.PS6:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS6_Definition = SequencerPlayerList[(int)PlaySlots.PS6];
                    break;
                case PlaySlots.PS7:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS7_Definition = SequencerPlayerList[(int)PlaySlots.PS7];
                    break;
                case PlaySlots.PS8:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS8_Definition = SequencerPlayerList[(int)PlaySlots.PS8];
                    break;
                case PlaySlots.PS9:
                    FT891S_CatManager.currentRadioState.DVS_Play_POS9_Definition = SequencerPlayerList[(int)PlaySlots.PS9];
                    break;
            }
        }
        DateTime PlayRecordStartTime = DateTime.MinValue;
        DateTime CH1_PlayStartDateTime = DateTime.MinValue;
        public async void SequencerPickerButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerPickerButtons.AddToSequencerListView:
                    if (SequencerPickerListView.SelectedIndex != -1)
                    {
                        var newItem = new DigitalVoiceSystemClass
                        {
                            ChannelSlot = SequencerPickerList[SequencerPickerListView.SelectedIndex].ChannelSlot,
                            RecordTranscript = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript,
                            RecordingTimeSpan = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan
                        };

                        if (SequencerPlayerListView.SelectedIndex != -1)
                        {
                            SequencerPlayerList[SequencerPlayerListView.SelectedIndex] = newItem;
                            
                            UpdateDVSPlayDefinitions((PlaySlots)SequencerPlayerListView.SelectedIndex);
                            
                            RefreshSequencePlayerListView();
                        }
                    }
                    break;
                case SequencerPickerButtons.EditTransscript:
                    if (SequencerPickerListView.SelectedIndex != -1)
                    {
                        DialogCompletedEventArgs dcea_TransscriptName = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName, SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript);

                        if (dcea_TransscriptName?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript = dcea_TransscriptName.InputValue;
                        }
                        else
                        {
                            if (SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript != "EMPTY")
                                SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript;
                            else
                                SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordTranscript = "UNNAMED";
                        }

                        RefreshSequencePickerListView();
                    }
                    break;
                case SequencerPickerButtons.EditDuration:
                    if (SequencerPickerListView.SelectedIndex != -1)
                    {
                        DialogCompletedEventArgs dcea_Duration = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingDuration, SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan);

                        if (dcea_Duration?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan = TimeSpan.FromSeconds(Convert.ToInt16(dcea_Duration.InputValue));
                        }
                        else
                            SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan = SequencerPickerList[SequencerPickerListView.SelectedIndex].RecordingTimeSpan;

                        RefreshSequencePickerListView();
                    }
                    break;
            }
        }

        private void HandlePlayChannelButton(byte button, ChannelSlots slot)
        {
            int index = (int)slot - 1;
            var channel = SequencerPickerList[index];

            if (channel.ActiveStatus == ActiveStates.IdleRecord)
            {
                if (channel.RecordingTimeSpan == TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdleRecord);
                }
                else
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdleRecord);
                }
            }
            else if (channel.ActiveStatus == ActiveStates.IdlePlay)
            {
                if (channel.RecordingTimeSpan != TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdlePlay);
                }
                else
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdleRecord);
                }
            }
            else if (channel.ActiveStatus == ActiveStates.Playing)
            {
                if (channel.RecordingTimeSpan != TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.Playing);
                }
                else
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdleRecord);
                }
            }
            else if (channel.ActiveStatus == ActiveStates.Recording)
            {
                if (channel.RecordingTimeSpan != TimeSpan.Zero)
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.Recording);
                }
                else
                {
                    SetSequencerPickerButtonSelection(button, ActiveStates.IdleRecord);
                }
            }
        }

        public async void CheckPlayBackStatus()
        {
            int TXCount = 0;

            //if (FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FT_710
            //    || FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FTX_1)
            //{
            //    foreach (DigitalVoiceSystemClass dvsc in SequencerPickerList)
            //    {
            //        if (dvsc.ActiveStatus == ActiveStates.Playing)
            //        {
            //            TXCount++;
            //        }
            //    }

            //    if (TXCount == 0)
            //    {
            //        if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
            //        {
            //            await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
            //        }
            //    }
            //}

            if (FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FT_710
                || FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FTX_1)
            {
                if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                {
                    SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;

                    SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH1, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus);
                }
            }
            else
            {
                if ((DateTime.Now - CH1_PlayStartDateTime) >= SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].RecordingTimeSpan)
                {
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                        SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH1, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus);
                    }
                }
            }
            if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH2, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus);
            }
            if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH3, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus);
            }
            if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH4, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus);
            }
            if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH5, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus);
            }

            if (FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FT_710
                || FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FTX_1)
            {
                FT891S_CatManager.currentRadioState.PlaybackState -= 1; 
            }

            switch (FT891S_CatManager.currentRadioState.PlaybackState)
            {
                //case PlaybackStates.Stopped:
                //    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                //    {
                //        SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                //        SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH1, SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus);
                //    }
                //    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Playing)
                //    {
                //        SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                //        SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH2, SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus);
                //    }
                //    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Playing)
                //    {
                //        SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                //        SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH3, SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus);
                //    }
                //    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Playing)
                //    {
                //        SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                //        SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH4, SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus);
                //    }
                //    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Playing)
                //    {
                //        SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                //        SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH5, SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus);
                //    }
                //    break;
                case PlaybackStates.PlayingCh1:
                    if (FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FT_710
                        || FT891S_CatManager.currentRadioState.RadioID == SelectRadio.RadioIdentifications.FTX_1)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Playing;
                        SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH1, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus);
                    }
                    break;
                case PlaybackStates.PlayingCh2:
                    SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH2, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh3:
                    SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH3, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh4:
                    SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH4, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh5:
                    SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerFunctionButtons.PlayRecordCH5, SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus);
                    break;
            }

            Console.Write("FT891S_CatManager.currentRadioState.PlaybackState = ");
            Console.WriteLine((int)FT891S_CatManager.currentRadioState.PlaybackState);
        }
        //public void CheckRecordingStatus()
        //{
        //    switch (FT891S_CatManager.currentRadioState.RecordingState)
        //    {
        //        case RecordingStates.Stopped:
        //            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Recording)
        //            {
        //                SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdleRecord;
        //                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH1, SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus);
        //            }
        //            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Recording)
        //            {
        //                SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdleRecord;
        //                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH2, SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus);
        //            }
        //            break;
        //        case RecordingStates.RecordingCh1:
        //            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Recording)
        //            {
        //                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH1, SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus);
        //            }
        //            break;
        //        case RecordingStates.RecordingCh2:
        //            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Recording)
        //            {
        //                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH2, SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus);
        //            }
        //            break;
        //        case RecordingStates.RecordingCh3:
        //            break;
        //        case RecordingStates.RecordingCh4:
        //            break;
        //        case RecordingStates.RecordingCh5:
        //            break;
        //    }

        //    Console.Write("FT891S_CatManager.currentRadioState.RecordingState = ");
        //    Console.WriteLine((int)FT891S_CatManager.currentRadioState.RecordingState);
        //}
        public void SetSequencerPickerButtonSelection(byte button, ActiveStates activeState)
        {
            switch (button)
            {
                case SequencerFunctionButtons.PlayRecordCH1:
                    ApplyChannelState(ChannelSlots.CH1, activeState, SequencePickerPlayButton1FontAwesome, SequencePickerPlayButton1Border);
                    break;
                case SequencerFunctionButtons.PlayRecordCH2:
                    ApplyChannelState(ChannelSlots.CH2, activeState, SequencePickerPlayButton2FontAwesome, SequencePickerPlayButton2Border);
                    break;
                case SequencerFunctionButtons.PlayRecordCH3:
                    ApplyChannelState(ChannelSlots.CH3, activeState, SequencePickerPlayButton3FontAwesome, SequencePickerPlayButton3Border);
                    break;
                case SequencerFunctionButtons.PlayRecordCH4:
                    ApplyChannelState(ChannelSlots.CH4, activeState, SequencePickerPlayButton4FontAwesome, SequencePickerPlayButton4Border);
                    break;
                case SequencerFunctionButtons.PlayRecordCH5:
                    ApplyChannelState(ChannelSlots.CH5, activeState, SequencePickerPlayButton5FontAwesome, SequencePickerPlayButton5Border);
                    break; 
            }
        }

        private void ApplyChannelState(ChannelSlots slot, ActiveStates activeState, FontAwesome.WPF.FontAwesome iconControl, Border border)
        {
            var channel = SequencerPickerList[(int)slot-1];
            channel.ActiveStatus = activeState;

            switch (activeState)
            {
                case ActiveStates.IdlePlay:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                    iconControl.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    border.ToolTip = "Play Idle - Click To Play Sequence";
                    break;
                case ActiveStates.Playing:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Play;
                    iconControl.Foreground = new SolidColorBrush(Colors.Red);
                    border.ToolTip = "Playing - Click To Stop Playing";
                    break;
                case ActiveStates.IdleRecord:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Circle;
                    iconControl.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                    border.ToolTip = "Record Idle - Click To Start Recording";
                    break;
                case ActiveStates.Recording:
                    iconControl.Icon = FontAwesome.WPF.FontAwesomeIcon.Circle;
                    iconControl.Foreground = new SolidColorBrush(Colors.Red);
                    border.ToolTip = "Recording - Click To Finish Recording";
                    break;
            }
        }
        
        bool PlayLoopActive = false;
        bool RandomisePauseTimeActive = false;
        public void SequencerPlayerButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerPlayerButtons.RandomisePauseTime:
                    RandomisePauseTimeToggle();
                    break;
                case SequencerPlayerButtons.RemoveSelectedSequence:
                    if (SequencerPlayerListView.SelectedIndex != -1)
                    {
                        EmptySequencePlayerSelectedItem(SequencerPlayerListView.SelectedIndex);
                        RefreshSequencePlayerListView();
                    }
                    break;
                case SequencerPlayerButtons.RemoveAllSequences:
                    DialogCompletedEventArgs dcear = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Request_DvsPlayerClear);

                    if (dcear?.Decision == DialogDecision.Primary)
                    {
                        EmptySequencePlayerList();
                        RefreshSequencePlayerListView();
                    }
                    break;
                case SequencerPlayerButtons.PlayStopSequence:
                    PlayStopSequenceToggle();
                    break;
                case SequencerPlayerButtons.PlayLoop:
                    LoopSequenceToggle();
                    break;
            }
        }
        private void RandomisePauseTimeToggle()
        {
            if (!(RandomisePauseTimeActive))
            {
                RandomisePauseTimeActive = true;
                RandomisePauseTimeFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                RandomisePauseTimeBorder.ToolTip = "Disable Random Pause Time";
            }
            else
            {
                RandomisePauseTimeActive = false;
                RandomisePauseTimeFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                RandomisePauseTimeBorder.ToolTip = "Enable Random Pause Time";
            }
        }
        public async void PlayStopSequenceToggle()
        {
            if (SequencePlayerDispatcherTimer.IsEnabled)
            {
                await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                
                SequencePlayerDispatcherTimer.Stop();
                PlayStopButtonBorder.ToolTip = "Start Sequence Player";
                PlayStopButtonIconFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                mainWindow.PlaySequenceBorder.Opacity = 0.2;
            }
            else
            {
                SequencePlayerDispatcherTimer.Stop();
                SequencePlayerDispatcherTimer.Interval = TimeSpan.Zero;
                SequencePlayerDispatcherTimer.Start();

                PlayStopButtonBorder.ToolTip = "Pause Sequence Player";
                PlayStopButtonIconFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                mainWindow.PlaySequenceBorder.Opacity = 1;

                SequencePlayerCurrentIndex = 0;
            }
        }
        public void LoopSequenceToggle()
        {
            if (!(PlayLoopActive))
            {
                PlayLoopActive = true;
                PlayLoopButtonIconFontAwesome.Foreground = new SolidColorBrush(Colors.Red);
                mainWindow.LoopSequenceBorder.Opacity = 1;
            }
            else
            {
                PlayLoopActive = false;
                PlayLoopButtonIconFontAwesome.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#7FFFFFFF");
                mainWindow.LoopSequenceBorder.Opacity = 0.2;
            }
        }
        public void EnableDisableOverWriteRecordings(ActiveStates activeState)
        {
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = activeState;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = activeState;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = activeState;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = activeState;
            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = activeState;

            Init_PlayButtons();
        }
        bool OverWriteRecording = false;
        bool EnableTX = false;
        private void SetOverWriteRecording(EnableDisableStates enableDisableState)
        {
            if (enableDisableState == EnableDisableStates.Disabled)
            {
                OverWriteRecording = false;
                OverWriteRecordingTextBlock.Foreground = new SolidColorBrush(Colors.White);
            }
            else
            {
                OverWriteRecording = true;
                OverWriteRecordingTextBlock.Foreground = new SolidColorBrush(Colors.Red);
            }
        }
        public async void SequencerFunctionButtonSelection(byte button)
        {
            switch (button)
            {
                case SequencerFunctionButtons.PlayRecordCH1:
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Playing;

                        CH1_PlayStartDateTime = DateTime.Now;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH1_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;

                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH1_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].RecordTranscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1].RecordTranscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH1, ChannelSlots.CH1);

                    FT891S_CatManager.currentRadioState.DVS_CH1_Definition = SequencerPickerList[SequencerFunctionButtons.PlayRecordCH1];
                    break;
                case SequencerFunctionButtons.PlayRecordCH2:
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Playing;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH2_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH2_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].RecordTranscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2].RecordTranscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH2, ChannelSlots.CH2);

                    FT891S_CatManager.currentRadioState.DVS_CH2_Definition = SequencerPickerList[SequencerFunctionButtons.PlayRecordCH2];
                    break;
                case SequencerFunctionButtons.PlayRecordCH3:
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Playing;
                        
                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH3_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH3_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].RecordTranscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3].RecordTranscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH3, ChannelSlots.CH3);

                    FT891S_CatManager.currentRadioState.DVS_CH3_Definition = SequencerPickerList[SequencerFunctionButtons.PlayRecordCH3];
                    break;
                case SequencerFunctionButtons.PlayRecordCH4:
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Playing;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH4_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH4_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].RecordTranscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4].RecordTranscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH4, ChannelSlots.CH4);

                    FT891S_CatManager.currentRadioState.DVS_CH4_Definition = SequencerPickerList[SequencerFunctionButtons.PlayRecordCH4];
                    break;
                case SequencerFunctionButtons.PlayRecordCH5:
                    if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Playing;

                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH5_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await Task.Delay(10);

                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, mainWindow._catManager.OutGoingDataLoopDelay);  
                        //} 
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;

                        //if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        //{
                        //    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                        //}
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH5_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].RecordTranscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5].RecordTranscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerFunctionButtons.PlayRecordCH5, ChannelSlots.CH5);

                    FT891S_CatManager.currentRadioState.DVS_CH5_Definition = SequencerPickerList[SequencerFunctionButtons.PlayRecordCH5];
                    break;
                case SequencerFunctionButtons.ToggleOverWriteRecordings:
                    if (!(OverWriteRecording))
                    {
                        SetOverWriteRecording(EnableDisableStates.Enabled);
                        EnableDisableOverWriteRecordings(ActiveStates.IdleRecord);
                    }
                    else
                    {
                        SetOverWriteRecording(EnableDisableStates.Disabled);
                        EnableDisableOverWriteRecordings(ActiveStates.IdlePlay);
                    }
                    break;
                case SequencerFunctionButtons.ToggleEnableTX:
                    if (!(EnableTX))
                    {
                        EnableTX = true;
                        EnableTXTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                        EnableTXONOFFTextBlock.Text = "ON";
                    }
                    else
                    {
                        if (EnableTX && FT891S_CatManager.currentRadioState.RadioID != SelectRadio.RadioIdentifications.FT_891)
                        {
                            await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                        EnableTX = false;
                        EnableTXTextBlock.Foreground = new SolidColorBrush(Colors.White);
                        EnableTXONOFFTextBlock.Text = "OFF";
                    }
                    break;
                case SequencerFunctionButtons.ResetAllToDefault:
                    DialogCompletedEventArgs dcear = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Request_DvsPlayerClear);

                    if (dcear?.Decision == DialogDecision.Primary)
                    {
                        EmptySequencePlayerList();
                        RefreshSequencePlayerListView();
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

        private void CreateSequenceListViewItem(ListView listView, DigitalVoiceSystemClass newItem)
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
                CreateValueLabel(newItem.RecordTranscript),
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