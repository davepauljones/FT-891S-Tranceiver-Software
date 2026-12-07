using Event_Horizon;
using FT891S_CatControl;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static YAESU_FT_891_Front_End.MyStructs;

namespace YAESU_FT_891_Front_End
{
    /// <summary>
    /// Interaction logic for SettingsUserControl.xaml
    /// </summary>
    public partial class SettingsUserControl : UserControl
    {
        MainWindow mainWindow;
        public SettingsUserControl()
        {
            InitializeComponent();
        }

        public void Init_MainWindow(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;

            if (FT891S_CatManager.currentRadioState.HasCATController == true)
                CATControllerToggleSwitch.IsChecked = true;
            else
                CATControllerToggleSwitch.IsChecked = false;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.fT891S_SerialPort.LoadComPorts();
        }

        private int selectedCOMPortDestination;
        private void ComPortDestinationTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock textBlock && textBlock.Tag is string selectedPort)
            {
                switch (selectedPort)
                {
                    case "0"://Rig CAT Port
                        selectedCOMPortDestination = 0;
                        CATControllerComPortNameTextBlock.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#444444");
                        ComPortNameTextBlock.Background = new SolidColorBrush(Colors.Black);
                        break;
                    case "1"://CAT Controller Port
                        selectedCOMPortDestination = 1;
                        ComPortNameTextBlock.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#444444");
                        CATControllerComPortNameTextBlock.Background = new SolidColorBrush(Colors.Black);
                        break;
                }
            }
        }
        private void ComPortTile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string selectedPort)
            {
                if (selectedCOMPortDestination >= 0 && selectedCOMPortDestination <= 1)
                {
                    switch (selectedCOMPortDestination)
                    {
                        case 0:
                            ComPortNameTextBlock.Text = selectedPort;
                            FT891S_CatManager.currentRadioState.ComPort = selectedPort;
                            mainWindow.ComportTextBlock.Text = selectedPort;
                            break;
                        case 1:
                            CATControllerComPortNameTextBlock.Text = selectedPort;
                            FT891S_CatManager.currentRadioState.CATControllerComPort = selectedPort;
                            //ComportTextBlock.Text = selectedPort;
                            break;
                    }

                    // The user clicked a specific COM port tile
                    System.Diagnostics.Debug.WriteLine($"Selected Port: {selectedPort}");
                }
                else
                {
                    // The user clicked a specific COM port tile
                    System.Diagnostics.Debug.WriteLine("Please select a serial port first");

                    // TODO: Highlight the active selection visually or initiate connection to the FT-891
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Save the current state back to disk
            RadioStateManager.SaveState(FT891S_CatManager.currentRadioState);

            EventHorizonRequesterNotification msg = new EventHorizonRequesterNotification(mainWindow, new OracleCustomMessage { MessageTitleTextBlock = "FT891S Information", InformationTextBlock = "You will have to restart FT891S for changes to take affect!" }, RequesterTypes.OK);
            msg.ShowDialog();
        }

        private void DeveloperModeButton_Click(object sender, RoutedEventArgs e)
        {
            SetDeveloperMode();
        }

        public void SetDeveloperMode(bool ReadModeOnly = false)
        {
            if (!(ReadModeOnly))
            {
                if (FT891S_CatManager.currentRadioState.DeveloperMode == (int)DeveloperModes.DeveloperMode_OFF)
                {
                    FT891S_CatManager.currentRadioState.DeveloperMode = (int)DeveloperModes.DeveloperMode_ON;
                    DeveloperModeTextBlock.Text = "ON";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "ON";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Visible;
                }
                else if (FT891S_CatManager.currentRadioState.DeveloperMode == (int)DeveloperModes.DeveloperMode_ON)
                {
                    FT891S_CatManager.currentRadioState.DeveloperMode = (int)DeveloperModes.DeveloperMode_OFF;
                    DeveloperModeTextBlock.Text = "OFF";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "OFF";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Collapsed;
                }
                else
                {
                    FT891S_CatManager.currentRadioState.DeveloperMode = (int)DeveloperModes.DeveloperMode_OFF;
                    DeveloperModeTextBlock.Text = "OFF";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "OFF";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                if (FT891S_CatManager.currentRadioState.DeveloperMode == (int)DeveloperModes.DeveloperMode_OFF)
                {
                    DeveloperModeTextBlock.Text = "OFF";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "OFF";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Collapsed;
                }
                else if (FT891S_CatManager.currentRadioState.DeveloperMode == (int)DeveloperModes.DeveloperMode_ON)
                {
                    DeveloperModeTextBlock.Text = "ON";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "ON";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Visible;
                }
                else
                {
                    FT891S_CatManager.currentRadioState.DeveloperMode = (int)DeveloperModes.DeveloperMode_OFF;
                    DeveloperModeTextBlock.Text = "OFF";
                    mainWindow.DeveloperModeOnOffTextBlock.Text = "OFF";
                    mainWindow.VoiceCommandStatusBarCanvas.Visibility = Visibility.Collapsed;
                }
            }
        }


        private void CallSignButton_Click(object sender, RoutedEventArgs e)
        {
            EventHorizonRequesterNotification msg = new EventHorizonRequesterNotification(mainWindow, new OracleCustomMessage { MessageTitleTextBlock = "FT891S Information Request", InformationTextBlock = "Please enter a valid call sign!" }, RequesterTypes.Input);
            //msg.ShowDialog();

            // Show the dialog and check if the user clicked "Enter" (true)
            if (msg.ShowDialog() == true)
            {
                // Retrieve the text entered by the user
                FT891S_CatManager.currentRadioState.CallSign = msg.InputResult;
                CallSignTextBlock.Text = msg.InputResult;
            }
        }

        private void ToggleSwitch_IsCheckedChanged(object sender, EventArgs e)
        {
            if (CATControllerToggleSwitch.IsChecked == false)
                FT891S_CatManager.currentRadioState.HasCATController = false;
            else
                FT891S_CatManager.currentRadioState.HasCATController = true;
        }
    }
}