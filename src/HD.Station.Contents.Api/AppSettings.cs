using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Api
{
    public class AppSettings
    {        
        public string ProviderId { get; set; }
        public string ProfileId { get; set; }
        public Guid AssetTypeLowresId { get; set; }
        public Guid AssetTypeDocsId { get; set; }
        public Guid AssetTypeRawId { get; set; }
        public Guid AssetTypeHDId { get; set; }
        public Guid AssetTypeHD422Id { get; set; }
        public Guid AssetTypeHD420Id { get; set; }
        public Guid AssetTypeSDId { get; set; }
        public Guid AssetTypeNoBarId { get; set; }
        public Guid ActivityId { get; set; }
        public string ConnString { get; set; }
    }

    public class Settings
    {
        public AppSettings AppSettings { get; set; }
    }
}
