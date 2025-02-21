using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;

namespace HD.Station.Contents.Models
{
    public class AssetPreviewApproveModel : ViewBase<Asset, Guid>
    {
        public AssetPreviewApproveModel()
        {
        }

        public AssetPreviewApproveModel(Asset model) : base(model)
        {
        }

        public string MimeType { get; set; }
        public MediaStatus Status { get; set; }
        public ApprovalStatus? ApprovalState { get; set; }
        public virtual bool IsActivated { get; set; }
        public string UploadedUser { get; set; }
        public DateTimeOffset? UploadedDate { get; set; }
        public long? PackageSize { get; set; }
        public string AssetTypeName { get; set; }
        public string OriginFileName { get; set; }
        public AssetType AssetType { get; set; }
        public Guid? MediaAssetId { get; set; }
        public Guid? AssetTypeId { get; set; }
        public Guid? ContentId { get; set; }
        public string Path { get; set; }
        public FileType FileType { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string Name { get; set; }
        public virtual List<AssetLocatorModel> AssetLocators { get; set; }
        public virtual MediaAsset MediaAsset { get; set; }
        public string DurationString { get { try { return Duration.ToString('.'); } catch (Exception) { return null; } } }
        public string StartTime => Timecode.ToString('.');
        public Timecode Duration => MediaAsset?.GetDuration() ?? new Timecode(0, FrameRateHelper.PAL);
        public Timecode Timecode { get; set; } = new Timecode(0, FrameRateHelper.PAL);
        public Timecode MarkIn { get; set; } = new Timecode(0, FrameRateHelper.PAL);
        public Timecode MarkOut { get; set; } = new Timecode(0, FrameRateHelper.PAL);
        public double StartOffset => MarkIn.TotalSeconds;
        public double EndOffset => MarkOut.TotalSeconds;

        public bool HasLowres { get; set; }

        public bool HasAuthorizerApprovalAssets { get; set; }
        public bool SupportApprovalMultiAsset { get; set; }

        public string? WebVttPath { get; set; }
        public string? FinalVideoStream { get; set; }



        public override Asset ToModel()
        {
            throw new NotImplementedException();
        }
    }
}
