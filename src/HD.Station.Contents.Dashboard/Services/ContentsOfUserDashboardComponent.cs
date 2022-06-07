using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class ContentsOfUserDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "ContentsOfUser";
        public override string Name => "ContentsOfUser";
        public override string Description => "ContentsOfUser";
        public override bool EnableResize => true;

        public override int Width => 3;

        public override int Height => 3;

        public override string ComponentName => nameof(ContentsOfUserViewComponent);

    }
}
