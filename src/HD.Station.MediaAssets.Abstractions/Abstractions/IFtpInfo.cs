using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets
{
    public interface IFtpInfo:ILocationInfo
    {
        string Identity { get; set; }
        string Password { get; set; }
        string Host { get; set; }
        int Port { get; set; }
    }
}
