using Microsoft.Phone.Controls;

namespace LockNote
{
    public partial class AboutPage : PhoneApplicationPage
    {
        public AboutPage()
        {
            InitializeComponent();
            versionTextBlock.Text = versionTextBlock.Text.Replace("%v", App.APP_VERSION);
        }
    }
}