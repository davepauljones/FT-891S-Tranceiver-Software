using System;

namespace YAESU_FT_891_Front_End
{
    public enum GuruMeditationType
    {
        GM_Input_DvsRecordingTranscriptName,
        GM_Input_DvsRecordingDuration,
        GM_Information_DvsStartRecording,
        GM_Information_DvsRecordingComplete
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
                        defaultInput: "CQ CQ This is G7UIV");
                    break;

                case GuruMeditationType.GM_Input_DvsRecordingDuration:
                    window.Configure(
                        mode: DialogMode.Input,
                        title: "FT-891S - Requires Input",
                        message: "Please enter a Duration:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.KeyboardOutline,
                        defaultInput: "10");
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

                default:
                    throw new ArgumentOutOfRangeException(nameof(guruMeditationType), guruMeditationType, null);
            }

            window.ShowDialog();

            var args = new DialogCompletedEventArgs(window.ResultDecision, window.ResultInputValue);
            ActionGuruMeditation(guruMeditationType, args);
            return args;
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
            }
        }
    }
}