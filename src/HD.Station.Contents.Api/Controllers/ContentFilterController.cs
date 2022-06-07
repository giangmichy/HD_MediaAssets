using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Data.SqlClient;
using Microsoft.Extensions.Options;
using HD.Station.Contents.Api.Views;
using System.IO;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Api.Controllers {
    [Route("api/[controller]")]
    public class ContentFilterController : Controller {
        private IMediaAssetService _mediaAssetService;
        private readonly IOptions<Settings> _settings;
        public ContentFilterController(
            IMediaAssetService contentStore,
            IOptions<Settings> setting
            ) {
            _mediaAssetService = contentStore;
            _settings = setting;
        }
        // GET api/ContentFilter
        [HttpPost]
        public JsonResult GetAll(string broadcastDate, string colName, string colVal) {
            var lstClip = new List<Clip>();
            using (var conn = new SqlConnection(_settings.Value.AppSettings.ConnString)) {

                var sql = @"
SELECT          MediaAssets.[Content].Id, MediaAssets.[Content].Code, MediaAssets.[Content].Name, MediaAssets.Programme.Name AS ProgrammeName, MediaAssets.[Content].BroadcastDate,
                MediaAssets.Asset.FileName,MediaAssets.Asset.Id AS AssetId, MediaAssets.Asset.PackageSize, 
                MediaAssets.MediaAsset.Duration, MediaAssets.MediaAsset.Timecode, MediaAssets.MediaAsset.Framerate_Numerator, MediaAssets.MediaAsset.Framerate_Demoniator, 
                MediaAssets.MediaAsset.MarkIn, MediaAssets.MediaAsset.MarkOut, 
				Censorship.ContentApproval.State AS QualityApproved, Censorship.ContentApproval.Note AS QualityApprovedComment,
                Workflow.Workflow.Id AS WorkflowId
FROM            MediaAssets.ContentActiveAsset INNER JOIN
                         MediaAssets.[Content] ON MediaAssets.ContentActiveAsset.ContentId = MediaAssets.[Content].Id INNER JOIN
                         MediaAssets.Asset ON MediaAssets.ContentActiveAsset.ActiveAssetId = MediaAssets.Asset.Id left JOIN
                         MediaAssets.MediaAsset  ON MediaAssets.MediaAsset.AssetId = MediaAssets.Asset.Id INNER JOIN
                         MediaAssets.AssetType ON MediaAssets.ContentActiveAsset.AssetTypeId = MediaAssets.AssetType.Id INNER JOIN
                         MediaAssets.Programme ON MediaAssets.[Content].ProgrammeId = MediaAssets.Programme.Id AND MediaAssets.[Content].ProgrammeId = MediaAssets.Programme.Id INNER JOIN 
						 Workflow.Workflow ON MediaAssets.[Content].Id=Workflow.Workflow.ExternalId INNER JOIN
						 Censorship.ContentApproval ON Censorship.ContentApproval.WorkflowId=Workflow.Workflow.Id INNER JOIN 						 
						 Workflow.Activity ON Activity.Id=Censorship.ContentApproval.ActivityId

WHERE Workflow.Activity.Id='" + _settings.Value.AppSettings.ActivityId + "' ";
                if (colName != null && colVal != null) {
                    sql += " AND " + colName + " LIKE N'%" + colVal + "%' ";
                }
                if (broadcastDate != null) {
                    var date = DateTime.Parse(broadcastDate);
                    lstClip = conn.Query<Clip>(sql).Where(a => a.BroadcastDate.Date == date.Date).ToList();
                }
                else {
                    lstClip = conn.Query<Clip>(sql).ToList();
                }
            }
            return Json(lstClip);
        }

        // GET api/ContentFilter/5
        [HttpGet("{id}")]
        public async Task<FileStreamResult> GetAsync(string id) {
            try {
                var assetId = Guid.Parse(id);
                var lstUrl = await _mediaAssetService.LstUncPathAsync(assetId);
                var path = "";
                if (lstUrl.Count > 0) {
                    foreach (var temp in lstUrl) {
                        var fileStream = new FileStream(temp, FileMode.Open, FileAccess.Read, FileShare.Read);
                        if (fileStream.Length > 0) {
                            path = temp;
                            fileStream.Position = 0;                            
                            return File(fileStream, "video/vnd.dlna.mpeg-tts", Path.GetFileName(temp));
                        }
                    }
                    return null;
                }
                else {
                    throw new Exception("File not found!");
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }        

        // PUT api/ContentFilter/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value) {
        }

        // DELETE api/ContentFilter/5
        [HttpDelete("{id}")]
        public void Delete(int id) {
        }
    }
}
