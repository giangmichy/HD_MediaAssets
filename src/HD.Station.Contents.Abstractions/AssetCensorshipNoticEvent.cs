namespace HD.Station.Contents
{
    public class AssetCensorshipNoticEvent : NotificationEvent
    {
        public Guid? AssetId { get; set; }
        public List<Guid>? AssetIds { get; set; }
    }
}
