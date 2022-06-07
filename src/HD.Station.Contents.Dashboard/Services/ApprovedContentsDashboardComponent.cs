using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class ApprovedContentsDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "ApprovedContents";
        public override string Name => "ApprovedContents";
        public override string Description => "ApprovedContents";
        public override bool EnableResize => true;

        public override int Width => 5;

        public override int Height => 6;

        public override string ComponentName => nameof(ApprovedContentsViewComponent);
        //public override IEnumerable<(int W, int H)> SizeArray => GetSupportedSizes();
        //public virtual IEnumerable<(int W, int H)> GetSupportedSizes()
        //{
        //    return new (int, int)[] {
        //        ( 5,6 )
        //    };
        //}
    }
}
