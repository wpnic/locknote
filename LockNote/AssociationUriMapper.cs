using System;
using System.Net;
using System.Windows.Navigation;

namespace LockNote
{
    public class AssociationUriMapper : UriMapperBase
    {
        string tempUri;
        public override Uri MapUri(Uri uri)
        {
            tempUri = HttpUtility.UrlDecode(uri.ToString());
            if (tempUri.Contains("locknote"))
            {
                string[] tempArray = tempUri.Split(':');
                return new Uri("/MainPage.xaml?apicontent=" + tempArray[1], UriKind.Relative);
            }
            return uri;
        }
    }
}
