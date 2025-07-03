using HD.Station.Contents.Data;

namespace HD.Station.Contents.Data
{
    public class ContentHasTags
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid TagId { get; set; }

        public virtual Content Content { get; set; }
        public virtual HashTag HashTag { get; set; }
    }
}
