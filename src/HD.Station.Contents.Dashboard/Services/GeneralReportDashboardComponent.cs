using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class GeneralReportDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "GeneralReport";
        public override string Name => "GeneralReport";
        public override string Description => "GeneralReport";
        public override bool EnableResize => true;

        public override int Width => 3;

        public override int Height => 3;

        public override string ComponentName => nameof(GeneralReportDashboardComponent);

    }
}
