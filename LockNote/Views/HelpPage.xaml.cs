using System;
using Microsoft.Phone.Controls;

namespace LockNote
{
    public partial class HelpPage : PhoneApplicationPage
    {
        public HelpPage()
        {
            InitializeComponent();
        }

        private async void LockScreenSettingsRectangle_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            LockScreenSettingsRectangle.Opacity = 0;
            await Windows.System.Launcher.LaunchUriAsync(new Uri("ms-settings-lock:"));
        }

        private void LockScreenSettingsRectangle_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e) => LockScreenSettingsRectangle.Opacity = 0.3;
    }
}