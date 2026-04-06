using LockNote.Resources;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Controls.Primitives;
using Microsoft.Phone.Shell;
using System;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;

namespace LockNote
{
    public partial class MainPage : PhoneApplicationPage
    {
        IsolatedStorageSettings settings;

        const double IDLE_OPACITY = 0;
        const double ACTIVE_OPACITY = 0.3;

        public MainPage()
        {
            InitializeComponent();
            settings = IsolatedStorageSettings.ApplicationSettings;
        }

        private void AboutRectangle_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            AboutRectangle.Opacity = IDLE_OPACITY;
            NavigationService.Navigate(new Uri("/Views/AboutPage.xaml", UriKind.Relative));
        }

        private void AboutRectangle_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e) => AboutRectangle.Opacity = ACTIVE_OPACITY;

        private void AskForTutorial()
        {
            MessageBoxResult result = MessageBox.Show(
                AppResources.firstStartContentString,
                AppResources.firstStartTitleString,
                MessageBoxButton.OKCancel
            );

            if (result == MessageBoxResult.OK)
                NavigationService.Navigate(new Uri("/Views/HelpPage.xaml", UriKind.Relative));

            settings["firstStart"] = false;
        }

        private void SetActivated(bool activated)
        {
            ShowTextToggleSwitch.IsChecked = activated;
            NoteTextBox.IsEnabled = activated;
            AddToLockScreenRectangle.IsHitTestVisible = activated;
            settings["showText"] = activated;
            RefreshLockscreen(NoteTextBox.Text, activated);
        }

        private void AddToLockScreenRectangle_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            AddToLockScreenRectangle.Opacity = IDLE_OPACITY;
            RefreshLockscreen(NoteTextBox.Text, true);
            MessageBox.Show(AppResources.addedMsgString, AppResources.addedMsgTitleString, MessageBoxButton.OK);
        }

        private void AddToLockScreenRectangle_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e) => AddToLockScreenRectangle.Opacity = ACTIVE_OPACITY;

        private void HandleVoiceCommands()
        {
            if (NavigationContext.QueryString.ContainsKey("cmd"))
            {
                string command = NavigationContext.QueryString["cmd"];
                switch (command)
                {
                    case "off":
                        SetActivated(false);
                        MessageBox.Show(
                            AppResources.offMsgContentString,
                            AppResources.offMsgTitleString,
                            MessageBoxButton.OK
                        );
                        NavigationContext.QueryString.Clear();
                        break;

                    case "on":
                        SetActivated(true);
                        MessageBox.Show(
                            AppResources.onMsgContentString,
                            AppResources.onMsgTitleString,
                            MessageBoxButton.OK
                        );
                        NavigationContext.QueryString.Clear();
                        break;

                    default:
                        break;
                }
            }

            if (NavigationContext.QueryString.ContainsKey("apicontent"))
            {
                string content = NavigationContext.QueryString["apicontent"];
                MessageBoxResult result = MessageBox.Show(
                    string.Format(AppResources.apiContentString1 + " \"" + content + "\" " + AppResources.apiContentString2, content),
                    AppResources.apiTitleString,
                    MessageBoxButton.OKCancel
                );

                if (result == MessageBoxResult.OK)
                {
                    SetActivated(true);
                    RefreshLockscreen(content, true);
                    MessageBox.Show(
                        AppResources.addedMsgString,
                        AppResources.addedMsgTitleString,
                        MessageBoxButton.OK
                    );
                    NavigationContext.QueryString.Clear();
                }
            }
        }

        private void HelpRectangle_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            HelpRectangle.Opacity = IDLE_OPACITY;
            NavigationService.Navigate(new Uri("/Views/HelpPage.xaml", UriKind.Relative));
        }

        private void HelpRectangle_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e) => HelpRectangle.Opacity = ACTIVE_OPACITY;

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (!settings.Contains("firstStart"))
                AskForTutorial();

            if (settings.Contains("note"))
                NoteTextBox.Text = (string)settings["note"];

            if (settings.Contains("showText"))
                ShowTextToggleSwitch.IsChecked = (bool)settings["showText"];
            else
            {
                settings.Add("showText", true);
                ShowTextToggleSwitch.IsChecked = true;
            }

            NoteTextBox.IsEnabled = (bool)ShowTextToggleSwitch.IsChecked;

            HandleVoiceCommands();
        }
        
        private void RefreshLockscreen(string text, bool refreshSettings)
        {
            ShellTile.ActiveTiles.First().Update(
                new FlipTileData()
                {
                    WideBackContent = text,
                    BackContent = text
                });

            if (refreshSettings)
                settings["note"] = text;

            NoteTextBox.Text = text.Length > 0 ? text : AppResources.placeholderString;
        }

        private void ShowTextToggleSwitch_Toggle(object sender, RoutedEventArgs e) => SetActivated(((ToggleSwitchButton)e.OriginalSource).IsChecked.GetValueOrDefault());  
    }
}