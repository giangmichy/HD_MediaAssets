using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;

namespace HD.Station.Contents.Data
{
    public class AssetDeleted
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? ContentId { get; set; }
        public Guid? AssetTypeId { get; set; }
        public string FileName { get; set; }
        public string? OriginFileName { get; set; }
        public DateTimeOffset? OriginLastModified { get; set; }
        public string? MimeType { get; set; }
        public long? PackageSize { get; set; }
        public DateTimeOffset? UploadedDate { get; set; }
        public string? UploadedUser { get; set; }
        [NotMapped]
        public byte[] Revision { get; set; }
        public Guid? ReferenceAssetId { get; set; }
        public int? ReferenceIndex { get; set; }
        public long? ReferenceStartByteOffset { get; set; }
        public MediaStatus Status { get; set; }
        public bool OriginLastModifiedPreserved { get; set; }

        public DateTimeOffset? RemovedDate { get; set; }
        public string? RemovedUser { get; set; }

        public FileType FileType { get; set; }
        public string? FileTypeDescription { get; set; }

        public ReferenceType? ReferenceType { get; set; }
        public string? ReferenceTypeDescription { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public string? StatusDescription { get; set; }


        public string Properties {  get; set; }

        //public virtual ICollection<AssetLocator> AssetLocator { get; set; }
        //public virtual ICollection<Scene> Scene { get; set; }
        //[ForeignKey(nameof(AssetTypeId))]
        //public virtual AssetType AssetType { get; set; }

        //public virtual MediaAsset MediaAsset { get; set; }
        //[ForeignKey(nameof(MimeType))]
        //public virtual MimeType MimeTypeNavigation { get; set; }

        //public virtual ICollection<MediaAssetTags> Tags { get; set; }
    }
}
