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
    public enum DvsRecordState
    {
        Stopped = 0,
        RecordingCh1 = 1,
        RecordingCh2 = 2,
        RecordingCh3 = 3,
        RecordingCh4 = 4,
        RecordingCh5 = 5
    }
    public enum DvsPlaybackState
    {
        Stopped = 0,
        PlayingCh1 = 1,
        PlayingCh2 = 2,
        PlayingCh3 = 3,
        PlayingCh4 = 4,
        PlayingCh5 = 5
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
        public int CH_Slot {  get; set; }
        public String RecordText { get; set; }
        public TimeSpan RecordingDuration { get; set; }

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        public CWDecoderEngine decoder;

        private readonly DispatcherTimer uiTelemetryTimer;
        private double latestPower;
        private bool hasPendingPower;
        private CWDecoderDiagnostic latestDiagnostic;
        private bool hasPendingDiagnostic;

        private List<DigitalVoiceSystemClass> RecordVoices = new List<DigitalVoiceSystemClass>
        {
            new DigitalVoiceSystemClass{ CH_Slot=1, RecordText="CQ CQ THIS IS G7UIV", RecordingDuration=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ CH_Slot=2, RecordText="CQ DX CQ DX QRZ", RecordingDuration=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ CH_Slot=3, RecordText="G7UIV LISTENING QRZ", RecordingDuration=TimeSpan.FromSeconds(2) },
            new DigitalVoiceSystemClass{ CH_Slot=4, RecordText="CQ CQ G7UIV LISTENING", RecordingDuration=TimeSpan.FromSeconds(3) },
            new DigitalVoiceSystemClass{ CH_Slot=5, RecordText="G7UIV CALLING CQ PHONETIC", RecordingDuration=TimeSpan.FromSeconds(3) }
        };
        private List<DigitalVoiceSystemClass> SequencerList = new List<DigitalVoiceSystemClass>();
        public DigitalVoiceSystem()
        {
            InitializeComponent();

            uiTelemetryTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(60)
            };
            uiTelemetryTimer.Tick += UiTelemetryTimer_Tick;
            uiTelemetryTimer.Start();

            Init_MorseCode();
        }

        private void Init_MorseCode()
        {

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


        public void ButtonSelection(byte buttonClicked)
        {
            switch (buttonClicked)
            {
                case TransportButtons.AddToSequencerListView:
                    if (RecordedVoiceListView.SelectedIndex != -1)
                    {
                        var newItem = new DigitalVoiceSystemClass
                        {
                            CH_Slot = RecordVoices[RecordedVoiceListView.SelectedIndex].CH_Slot,
                            RecordText = RecordVoices[RecordedVoiceListView.SelectedIndex].RecordText,
                            RecordingDuration = RecordVoices[RecordedVoiceListView.SelectedIndex].RecordingDuration
                        };

                        SequencerList.Add(newItem);

                        StackPanel sp = new StackPanel();

                        sp.Orientation = Orientation.Horizontal;
                        sp.Height = 24;

                        Label slotLabel = new Label { Content = newItem.CH_Slot, Foreground = new SolidColorBrush(Colors.White) };
                        Label recordedTextLabel = new Label { Content = newItem.RecordText, Foreground = new SolidColorBrush(Colors.White) };
                        Label recordingDurationTextLabel = new Label { Content = newItem.RecordingDuration.Seconds, Foreground = new SolidColorBrush(Colors.White) };

                        sp.Children.Add(slotLabel);
                        sp.Children.Add(recordedTextLabel);
                        sp.Children.Add(recordingDurationTextLabel);

                        SequencerListView.Items.Add(sp);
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