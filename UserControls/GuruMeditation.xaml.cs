using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FontAwesome.WPF;

namespace YAESU_FT_891_Front_End
{
    /// <summary>
    /// Interaction logic for GuruMeditation.xaml
    /// </summary>
    
        public enum DialogMode
        {
            Information,
            Requester,
            Input
        }

        public enum DialogDecision
        {
            None = 0,
            Primary = 1,
            Secondary = 2
        }

        public class DialogCompletedEventArgs : EventArgs
        {
            public DialogDecision Decision { get; }
            public string InputValue { get; }

            public DialogCompletedEventArgs(DialogDecision decision, string inputValue)
            {
                Decision = decision;
                InputValue = inputValue;
            }
        }

        public partial class GuruMeditation : UserControl
        {
            public event EventHandler<DialogCompletedEventArgs> Completed;

            public GuruMeditation()
            {
                InitializeComponent();
                ApplyModeDefaults(Mode);
            }

            #region Dependency Properties

            public static readonly DependencyProperty ModeProperty =
                DependencyProperty.Register(nameof(Mode), typeof(DialogMode), typeof(GuruMeditation),
                    new PropertyMetadata(DialogMode.Requester, OnModeChanged));

            public DialogMode Mode
            {
                get => (DialogMode)GetValue(ModeProperty);
                set => SetValue(ModeProperty, value);
            }

            public static readonly DependencyProperty HeaderCaptionProperty =
                DependencyProperty.Register(nameof(HeaderCaption), typeof(string), typeof(GuruMeditation),
                    new PropertyMetadata("NOTIFICATION"));

            public string HeaderCaption
            {
                get => (string)GetValue(HeaderCaptionProperty);
                set => SetValue(HeaderCaptionProperty, value);
            }

            public static readonly DependencyProperty TitleProperty =
                DependencyProperty.Register(nameof(Title), typeof(string), typeof(GuruMeditation),
                    new PropertyMetadata("Could not connect to a database"));

            public string Title
            {
                get => (string)GetValue(TitleProperty);
                set => SetValue(TitleProperty, value);
            }

            public static readonly DependencyProperty MessageProperty =
                DependencyProperty.Register(nameof(Message), typeof(string), typeof(GuruMeditation),
                    new PropertyMetadata("Choose an option or enter a value to continue."));

            public string Message
            {
                get => (string)GetValue(MessageProperty);
                set => SetValue(MessageProperty, value);
            }

            public static readonly DependencyProperty IconProperty =
                DependencyProperty.Register(nameof(Icon), typeof(FontAwesomeIcon), typeof(GuruMeditation),
                    new PropertyMetadata(FontAwesomeIcon.Warning));

            public FontAwesomeIcon Icon
            {
                get => (FontAwesomeIcon)GetValue(IconProperty);
                set => SetValue(IconProperty, value);
            }

            public static readonly DependencyProperty ShowInputProperty =
                DependencyProperty.Register(nameof(ShowInput), typeof(bool), typeof(GuruMeditation),
                    new PropertyMetadata(false));

            public bool ShowInput
            {
                get => (bool)GetValue(ShowInputProperty);
                set => SetValue(ShowInputProperty, value);
            }

            public static readonly DependencyProperty InputTextProperty =
                DependencyProperty.Register(nameof(InputText), typeof(string), typeof(GuruMeditation),
                    new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

            public string InputText
            {
                get => (string)GetValue(InputTextProperty);
                set => SetValue(InputTextProperty, value);
            }

            public static readonly DependencyProperty PrimaryButtonTextProperty =
                DependencyProperty.Register(nameof(PrimaryButtonText), typeof(string), typeof(GuruMeditation),
                    new PropertyMetadata("Yes"));

            public string PrimaryButtonText
            {
                get => (string)GetValue(PrimaryButtonTextProperty);
                set => SetValue(PrimaryButtonTextProperty, value);
            }

            public static readonly DependencyProperty SecondaryButtonTextProperty =
                DependencyProperty.Register(nameof(SecondaryButtonText), typeof(string), typeof(GuruMeditation),
                    new PropertyMetadata("No"));

            public string SecondaryButtonText
            {
                get => (string)GetValue(SecondaryButtonTextProperty);
                set => SetValue(SecondaryButtonTextProperty, value);
            }

            public static readonly DependencyProperty ShowSecondaryButtonProperty =
                DependencyProperty.Register(nameof(ShowSecondaryButton), typeof(bool), typeof(GuruMeditation),
                    new PropertyMetadata(true));

            public bool ShowSecondaryButton
            {
                get => (bool)GetValue(ShowSecondaryButtonProperty);
                set => SetValue(ShowSecondaryButtonProperty, value);
            }

            #endregion

            private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (d is GuruMeditation control && e.NewValue is DialogMode mode)
                {
                    control.ApplyModeDefaults(mode);
                }
            }

            private void ApplyModeDefaults(DialogMode mode)
            {
                switch (mode)
                {
                    case DialogMode.Information:
                        ShowInput = false;
                        ShowSecondaryButton = false;
                        PrimaryButtonText = "OK";
                        Icon = FontAwesomeIcon.InfoCircle;
                        break;

                    case DialogMode.Requester:
                        ShowInput = false;
                        ShowSecondaryButton = true;
                        PrimaryButtonText = "Yes";
                        SecondaryButtonText = "No";
                        Icon = FontAwesomeIcon.QuestionCircle;
                        break;

                    case DialogMode.Input:
                        ShowInput = true;
                        ShowSecondaryButton = true;
                        PrimaryButtonText = "OK";
                        SecondaryButtonText = "Cancel";
                        Icon = FontAwesomeIcon.PencilSquare;
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            InputTextBox.Focus();
                            InputTextBox.SelectAll();
                        }));
                        break;
                }
            }

            public void Configure(
                DialogMode mode,
                string title,
                string message,
                string headerCaption = "NOTIFICATION",
                FontAwesomeIcon? icon = null,
                string defaultInput = "",
                string primaryText = null,
                string secondaryText = null)
            {
                Mode = mode;
                ApplyModeDefaults(mode);

                HeaderCaption = headerCaption;
                Title = title;
                Message = message;
                InputText = defaultInput ?? string.Empty;

                if (icon.HasValue)
                    Icon = icon.Value;
                if (!string.IsNullOrWhiteSpace(primaryText))
                    PrimaryButtonText = primaryText;
                if (!string.IsNullOrWhiteSpace(secondaryText))
                    SecondaryButtonText = secondaryText;
            }

            private void PrimaryButton_Click(object sender, RoutedEventArgs e)
            {
                RaiseCompleted(DialogDecision.Primary);
            }

            private void SecondaryButton_Click(object sender, RoutedEventArgs e)
            {
                RaiseCompleted(DialogDecision.Secondary);
            }

            private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    RaiseCompleted(DialogDecision.Primary);
                }
                else if (e.Key == Key.Escape)
                {
                    e.Handled = true;
                    RaiseCompleted(DialogDecision.Secondary);
                }
            }

            private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
            {
                // Allows dragging if hosted inside a borderless Window
                Window parentWindow = Window.GetWindow(this);
                if (parentWindow != null && e.LeftButton == MouseButtonState.Pressed)
                {
                    parentWindow.DragMove();
                }
            }

            private void RaiseCompleted(DialogDecision decision)
            {
                Completed?.Invoke(this, new DialogCompletedEventArgs(decision, InputText));
            }
        }
    }
