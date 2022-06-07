using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class AssetDownloadDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "AssetDownload";
        public override string Name => "AssetDownload";
        public override string Description => "AssetDownload";
        public override bool EnableResize => true;

        public override int Width => 5;

        public override int Height => 6;

        public override string ComponentName => nameof(AssetDownloadDashboardComponent);
        //public override IEnumerable<(int W, int H)> SizeArray => GetSupportedSizes();
        //public virtual IEnumerable<(int W, int H)> GetSupportedSizes()
        //{
        //    return new (int, int)[] {
        //        ( 5,6 )
        //    };
        //}
    }
}
