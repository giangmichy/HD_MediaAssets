namespace HD.Station.Dashboard.Mvc
{
    public class MultiPlatformReportDashboardComponent : DashboardComponent
    {
        public override string DisplayName => "MultiPlatformReport";
        public override string Name => "MultiPlatformReport";
        public override string Description => "MultiPlatformReport";
        public override bool EnableResize => true;

        public override int Width => 12;

        public override int Height => 5;

        public override string ComponentName => nameof(MultiPlatformReportDashboardComponent);

        //public override IEnumerable<(int W, int H)> SizeArray => GetSupportedSizes();
        //public virtual IEnumerable<(int W, int H)> GetSupportedSizes()
        //{
        //    return new (int, int)[] {
        //        ( 5,6 )
        //    };
        //}
    }
}
