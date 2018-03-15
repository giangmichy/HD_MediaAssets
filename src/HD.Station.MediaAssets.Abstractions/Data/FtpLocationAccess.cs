using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class FtpLocationAccess : LocationAccess, IFtpInfo
    {
        public string Identity { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string RootPath => Path;
        public bool UncReadable => Readable;
        public bool UncWriteable => Writeable;
        public override AccessType AccessType { get => AccessType.Ftp; set => base.AccessType = AccessType.Ftp; }
    }
}
