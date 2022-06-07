using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Manager
{
    public class ContentThumbnailModel:Entity
    {
        public Guid ThumbnailAssetId { get => GetProperty<Guid>(); set => SetProperty(value); }
    }
}
