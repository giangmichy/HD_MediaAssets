using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class ApprovedContentsReportDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "Approved Contents Report";
        public override string Name => "ApprovedContentsReport";
        public override string Description => "Approved Contents Report";
        public override bool EnableResize => true;

        public override int Width => 5;

        public override int Height => 6;

        public override string ComponentName => nameof(ApprovedContentsReportViewComponent);
        //public override IEnumerable<(int W, int H)> SizeArray => GetSupportedSizes();
        //public virtual IEnumerable<(int W, int H)> GetSupportedSizes()
        //{
        //    return new (int, int)[] {
        //        ( 5,6 )
        //    };
        //}
    }
}
