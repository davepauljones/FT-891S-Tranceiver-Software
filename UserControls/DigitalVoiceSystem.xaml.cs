using CWDecoder;
using FT891S_CatControl;
using System;
using System.Collections.Generic;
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
        public const int PlayRecordCH1 = 0;
        public const int PlayRecordCH2 = 1;
        public const int PlayRecordCH3 = 2;
        public const int PlayRecordCH4 = 3;
        public const int PlayRecordCH5 = 4;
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
        public const int ToggleOverWriteRecordings = 0;
        public const int ToggleRecordToSdCard = 1;
        public const int AddToSequencerListView = 3;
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
        public String RecordTransscript { get; set; }
        public TimeSpan RecordingTimeSpan { get; set; } = TimeSpan.Zero;
        public DateTime LastPlayingDateTime { get; set; } = DateTime.MinValue;
        public ActiveStates ActiveStatus { get; set; } = ActiveStates.IdleRecord;

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        public CWDecoderEngine decoder;

        private readonly DispatcherTimer uiTelemetryTimer;
        private double latestPower;
        private bool hasPendingPower;
        private CWDecoderDiagnostic latestDiagnostic;
        private bool hasPendingDiagnostic;

        private MainWindow mainWindow;

        private List<DigitalVoiceSystemClass> SequencerPickerList = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH1, RecordTransscript="EMPTY STATUS NOT WORK", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH2, RecordTransscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH3, RecordTransscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH4, RecordTransscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
            new DigitalVoiceSystemClass{ ChannelSlot=ChannelSlots.CH5, RecordTransscript="EMPTY", RecordingTimeSpan=TimeSpan.Zero },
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
        }

        public void SetMainWindow(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;

            LoadSavedSequencerPickerList();

            Init_DVS();
        }

        private void LoadSavedSequencerPickerList()
        {
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1] = FT891S_CatManager.currentRadioState.DVS_CH1_Definition;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2] = FT891S_CatManager.currentRadioState.DVS_CH2_Definition;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3] = FT891S_CatManager.currentRadioState.DVS_CH3_Definition;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4] = FT891S_CatManager.currentRadioState.DVS_CH4_Definition;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5] = FT891S_CatManager.currentRadioState.DVS_CH5_Definition;

            //overwrite the slot to fixed value CH1 etc
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ChannelSlot = ChannelSlots.CH1;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ChannelSlot = ChannelSlots.CH2;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ChannelSlot = ChannelSlots.CH3;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ChannelSlot = ChannelSlots.CH4;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ChannelSlot = ChannelSlots.CH5;
            //overwrite the slot to fixed value CH1 etc
        }
        private void Init_DVS()
        {
            RefreshSequencePickerListView();

            Init_PlayButtons();
        }
        private void Init_PlayButtons()
        {
            HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH1, ChannelSlots.CH1);
            HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH2, ChannelSlots.CH2);
            HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH3, ChannelSlots.CH3);
            HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH4, ChannelSlots.CH4);
            HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH5, ChannelSlots.CH5);
        }

        private void RefreshSequencePickerListView()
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

        DateTime PlayRecordStartTime = DateTime.MinValue;
        DateTime CH1_PlayStartDateTime = DateTime.MinValue;
        public async void SequencerPickerButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case SequencerPickerButtons.PlayRecordCH1:
                    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Playing;

                        CH1_PlayStartDateTime = DateTime.Now;

                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH1_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay); 
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH1_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }  
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].RecordTransscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].RecordTransscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH1, ChannelSlots.CH1);

                    FT891S_CatManager.currentRadioState.DVS_CH1_Definition = SequencerPickerList[SequencerPickerButtons.PlayRecordCH1];
                    break;
                case SequencerPickerButtons.PlayRecordCH2:
                    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Playing;
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH2_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH2_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].RecordTransscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].RecordTransscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH2, ChannelSlots.CH2);

                    FT891S_CatManager.currentRadioState.DVS_CH2_Definition = SequencerPickerList[SequencerPickerButtons.PlayRecordCH2];
                    break;
                case SequencerPickerButtons.PlayRecordCH3:
                    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Playing;
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH3_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH3_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].RecordTransscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].RecordTransscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH3, ChannelSlots.CH3);

                    FT891S_CatManager.currentRadioState.DVS_CH3_Definition = SequencerPickerList[SequencerPickerButtons.PlayRecordCH3];
                    break;
                case SequencerPickerButtons.PlayRecordCH4:
                    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Playing;
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH4_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH4_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].RecordTransscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].RecordTransscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }

                    HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH4, ChannelSlots.CH4);

                    FT891S_CatManager.currentRadioState.DVS_CH4_Definition = SequencerPickerList[SequencerPickerButtons.PlayRecordCH4];
                    break;
                case SequencerPickerButtons.PlayRecordCH5:
                    if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.IdlePlay)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Playing;
                        //Go ahead & Play
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_CH5_PlaybackStart }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Playing)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Stop Playing
                        await mainWindow._catManager.SendCatCommandAsync("PB", new object[] { 0, (int)PlayBack.DVS_PlaybackStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.IdleRecord)
                    {
                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Information_DvsStartRecording);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Recording;
                            //Go ahead & Start Recording
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].RecordingTimeSpan = TimeSpan.FromMilliseconds(10);
                            PlayRecordStartTime = DateTime.Now;
                            await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_CH5_RecordingStartStop }, mainWindow._catManager.OutGoingDataLoopDelay);
                        }
                    }
                    else if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Recording)
                    {
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                        //Go ahead & Finish Recording & Goto Idle Play
                        SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].RecordingTimeSpan = DateTime.Now - PlayRecordStartTime;
                        await mainWindow._catManager.SendCatCommandAsync("LM", new object[] { 0, (int)LoadMessage.DVS_RecordingStop }, mainWindow._catManager.OutGoingDataLoopDelay);

                        DialogCompletedEventArgs dcea = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Input_DvsRecordingTranscriptName);

                        if (dcea?.Decision == DialogDecision.Primary)
                        {
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].RecordTransscript = dcea.InputValue;
                        }
                        else
                            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].RecordTransscript = "UNNAMED";

                        RefreshSequencePickerListView();
                    }
                    
                    HandlePlayChannelButton(SequencerPickerButtons.PlayRecordCH5, ChannelSlots.CH5);

                    FT891S_CatManager.currentRadioState.DVS_CH5_Definition = SequencerPickerList[SequencerPickerButtons.PlayRecordCH5];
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

        public void CheckPlayBackStatus()
        {
            if ((DateTime.Now - CH1_PlayStartDateTime) >= SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].RecordingTimeSpan)
            {
                if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus == ActiveStates.Playing)
                {
                    SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.IdlePlay;
                    SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH1, SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus);
                }
            }
            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH2, SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus);
            }
            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH3, SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus);
            }
            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH4, SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus);
            }
            if (SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus == ActiveStates.Playing)
            {
                SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.IdlePlay;
                SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH5, SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus);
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
                    //SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = ActiveStates.Playing;
                    //SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH1, SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh2:
                    SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH2, SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh3:
                    SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH3, SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh4:
                    SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH4, SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus);
                    break;
                case PlaybackStates.PlayingCh5:
                    SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = ActiveStates.Playing;
                    SetSequencerPickerButtonSelection(SequencerPickerButtons.PlayRecordCH5, SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus);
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
                case SequencerPickerButtons.PlayRecordCH1:
                    ApplyChannelState(ChannelSlots.CH1, activeState, SequencePickerPlayButton1FontAwesome, SequencePickerPlayButton1Border);
                    break;
                case SequencerPickerButtons.PlayRecordCH2:
                    ApplyChannelState(ChannelSlots.CH2, activeState, SequencePickerPlayButton2FontAwesome, SequencePickerPlayButton2Border);
                    break;
                case SequencerPickerButtons.PlayRecordCH3:
                    ApplyChannelState(ChannelSlots.CH3, activeState, SequencePickerPlayButton3FontAwesome, SequencePickerPlayButton3Border);
                    break;
                case SequencerPickerButtons.PlayRecordCH4:
                    ApplyChannelState(ChannelSlots.CH4, activeState, SequencePickerPlayButton4FontAwesome, SequencePickerPlayButton4Border);
                    break;
                case SequencerPickerButtons.PlayRecordCH5:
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
        public void EnableDisableOverWriteRecordings(ActiveStates activeState)
        {
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH1].ActiveStatus = activeState;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH2].ActiveStatus = activeState;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH3].ActiveStatus = activeState;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH4].ActiveStatus = activeState;
            SequencerPickerList[SequencerPickerButtons.PlayRecordCH5].ActiveStatus = activeState;

            Init_PlayButtons();
        }
        bool OverWriteRecording = false;
        bool RecordSdCard = false;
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
        public void SequencerFunctionButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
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