using System;
using System.Globalization;

namespace YAESU_FT_891_Front_End
{
    public enum GuruMeditationType
    {
        GM_Input_DvsRecordingTranscriptName,
        GM_Input_DvsRecordingDuration,
        GM_Information_DvsStartRecording,
        GM_Information_DvsRecordingComplete,
        GM_Request_DvsPlayerClear,
        GM_Warning_SWRBandSweep
    }

    public class GuruMeditationWindowHelper
    {
        private readonly MainWindow mainWindow;

        public GuruMeditationWindowHelper(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));
        }

        public DialogCompletedEventArgs ShowGuruMeditation(GuruMeditationType guruMeditationType)
        {
            return ShowGuruMeditation<string>(guruMeditationType, null);
        }

        public DialogCompletedEventArgs ShowGuruMeditation<T>(
            GuruMeditationType guruMeditationType,
            T existingValue)
        {
            var window = new GuruMeditationWindow(mainWindow);

            switch (guruMeditationType)
            {
                case GuruMeditationType.GM_Input_DvsRecordingTranscriptName:
                    window.Configure(
                        mode: DialogMode.Input,
                        title: "FT-891S - Requires Input",
                        message: "Please enter a transcript name:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.KeyboardOutline,
                        defaultInput: ResolveDefaultInput(existingValue, "CQ CQ This is G7UIV"));
                    break;

                case GuruMeditationType.GM_Input_DvsRecordingDuration:
                    window.Configure(
                        mode: DialogMode.Input,
                        title: "FT-891S - Requires Input",
                        message: "Please enter a duration (seconds):",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.KeyboardOutline,
                        defaultInput: ResolveDurationSeconds(existingValue, "10"));
                    break;

                case GuruMeditationType.GM_Information_DvsStartRecording:
                    window.Configure(
                        mode: DialogMode.Requester,
                        title: "FT-891S - Information",
                        message: "Pick up the rig microphone and click YES to start recording:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Microphone,
                        defaultInput: "");
                    break;

                case GuruMeditationType.GM_Information_DvsRecordingComplete:
                    window.Configure(
                        mode: DialogMode.Information,
                        title: "FT-891S - Information",
                        message: "Recording Ended:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Info,
                        defaultInput: "");
                    break;
                case GuruMeditationType.GM_Request_DvsPlayerClear:
                    window.Configure(
                        mode: DialogMode.Requester,
                        title: "FT-891S - Requester",
                        message: "Clear Player List:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Warning,
                        defaultInput: "");
                    break;
                case GuruMeditationType.GM_Warning_SWRBandSweep:
                    window.Configure(
                        mode: DialogMode.Warning,
                        title: "FT-891S - Warning",
                        message: "Set your ouput power to MIN 5W and set MODE to FM_N:",
                        headerCaption: "SWR Band Sweep",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Warning,
                        defaultInput: "");
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(guruMeditationType), guruMeditationType, null);
            }

            window.ShowDialog();

            var args = new DialogCompletedEventArgs(window.ResultDecision, window.ResultInputValue);
            ActionGuruMeditation(guruMeditationType, args);
            return args;
        }

        private static string ResolveDefaultInput<T>(T existingValue, string fallback)
        {
            if (existingValue == null)
                return fallback;

            var text = existingValue.ToString();
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
        }
        private static string ResolveDurationSeconds<T>(T existingValue, string fallback)
        {
            if (existingValue == null)
                return fallback;

            if (existingValue is TimeSpan ts)
                return ((int)Math.Round(ts.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

            if (existingValue is IFormattable formattable)
                return formattable.ToString(null, CultureInfo.InvariantCulture);

            var text = existingValue.ToString();
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
        }

        public void ActionGuruMeditation(GuruMeditationType guruMeditationType, DialogCompletedEventArgs e = null)
        {
            switch (guruMeditationType)
            {
                case GuruMeditationType.GM_Input_DvsRecordingTranscriptName:
                    if (e?.Decision == DialogDecision.Primary)
                    {
                        string transcriptName = e.InputValue;
                        // TODO: Save or use transcriptName
                    }
                    break;

                case GuruMeditationType.GM_Information_DvsStartRecording:
                    if (e?.Decision == DialogDecision.Primary)
                    {
                        // TODO: Start DVS recording here after user clicks OK
                    }
                    break;

                case GuruMeditationType.GM_Information_DvsRecordingComplete:
                    // TODO: Any post-acknowledgement cleanup
                    break;
                case GuruMeditationType.GM_Request_DvsPlayerClear:
                    // TODO: Any post-acknowledgement cleanup
                    break;
            }
        }
    }
}