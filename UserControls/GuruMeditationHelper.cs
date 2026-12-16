using System;
using System.Windows;

namespace YAESU_FT_891_Front_End
{
    public enum GuruMeditationType
    {
        GM_Input_DvsRecordingTranscriptName,
        GM_Information_DvsStartRecording,
        GM_Information_DvsRecordingComplete
    }

    public class GuruMeditationHelper
    {
        private readonly MainWindow mainWindow;
        private GuruMeditationType? currentType;

        public GuruMeditationHelper(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));
            //this.mainWindow.GuruMeditation.Completed += GuruMeditation_Completed;
        }

        public void ShowGuruMeditation(GuruMeditationType guruMeditationType)
        {
            currentType = guruMeditationType;

            switch (guruMeditationType)
            {
                case GuruMeditationType.GM_Input_DvsRecordingTranscriptName:
                    mainWindow.GuruMeditation.Configure(
                        mode: DialogMode.Input,
                        title: "FT-891S - Requires Input",
                        message: "Please enter a transcript name:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.KeyboardOutline,
                        defaultInput: "CQ CQ This is G7UIV");
                    break;

                case GuruMeditationType.GM_Information_DvsStartRecording:
                    mainWindow.GuruMeditation.Configure(
                        mode: DialogMode.Information,
                        title: "FT-891S - Information",
                        message: "Pick up the rig microphone and click OK to start recording:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Info,
                        defaultInput: "");
                    break;

                case GuruMeditationType.GM_Information_DvsRecordingComplete:
                    mainWindow.GuruMeditation.Configure(
                        mode: DialogMode.Information,
                        title: "FT-891S - Information",
                        message: "Recording Ended:",
                        headerCaption: "Digital Voice System",
                        icon: FontAwesome.WPF.FontAwesomeIcon.Info,
                        defaultInput: "");
                    break;

                default:
                    currentType = null;
                    throw new ArgumentOutOfRangeException(nameof(guruMeditationType), guruMeditationType, null);
            }

            mainWindow.GuruMeditation.Visibility = Visibility.Visible;
        }

        //private void GuruMeditation_Completed(object sender, DialogCompletedEventArgs e)
        //{
        //    mainWindow.GuruMeditation.Visibility = Visibility.Collapsed;

        //    if (!currentType.HasValue)
        //        return;

        //    GuruMeditationType completedType = currentType.Value;
        //    currentType = null;

        //    ActionGuruMeditation(completedType, e);
        //}

        public void HandleCompleted(DialogCompletedEventArgs e)
        {
            mainWindow.GuruMeditation.Visibility = Visibility.Collapsed;

            if (!currentType.HasValue)
                return;

            GuruMeditationType completedType = currentType.Value;
            currentType = null;

            ActionGuruMeditation(completedType, e);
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