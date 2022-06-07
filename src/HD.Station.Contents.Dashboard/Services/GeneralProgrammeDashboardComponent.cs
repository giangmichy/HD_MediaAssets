using System;
using System.Collections.Generic;
using System.Text;


namespace HD.Station.Dashboard.Mvc
{
    public class GeneralProgrammeDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "GeneralProgramme";
        public override string Name => "GeneralProgramme";
        public override string Description => "GeneralProgramme";
        public override bool EnableResize => true;

        public override int Width => 3;

        public override int Height => 3;

        public override string ComponentName => nameof(GeneralProgrammeDashboardComponent);

    }
}
