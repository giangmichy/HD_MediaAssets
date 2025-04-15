using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class ContentOpenIdConnectOptions
    {
        public string? Authority { get; set; }

        public string? ClientId { get; set; }

        public string? ClientSecret { get; set; }

        public string? RedirectURI { get; set; }

        public string? SilentRedirectURI { get; set; }

        public string? ResponseType { get; set; }

        public string? Scope { get; set; }

        public string? PostLogoutRedirectURI { get; set; }
    }
}
