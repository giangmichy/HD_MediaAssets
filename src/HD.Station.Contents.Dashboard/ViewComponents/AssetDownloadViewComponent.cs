using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Dashboard.ViewComponents.Models;
using HD.Station.Security;
using HD.Station.Security.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HD.Station.Contents.Dashboard.Extensions;
using HD.Station.MediaAssets;

namespace HD.Station.Dashboard.Mvc
{
    public class AssetDownloadViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IAssetStore _assetStore;
       
        private IAssetDownloadStore _assetDownload;
        private IProgrammeManager _programme;
        private IContentApprovalManager _contentApproval;

        public AssetDownloadViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme,
            IContentApprovalManager contentApproval,
            IAssetDownloadStore assetDownload,
             IAssetStore assetStore
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
            _contentApproval = contentApproval;
            _assetDownload = assetDownload;
            _assetStore = assetStore;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var datenow = DateTime.Now;
            //var dateString = "12/16/2020 0:00:02 AM";
           // var datenow = DateTime.Parse(dateString, System.Globalization.CultureInfo.InvariantCulture);
            var user = HttpContext.User.GetName();
            var resultDownload = _assetDownload.Query();
            var resultDownloadOfUser = resultDownload.Where(m => m.UserName == user);
            var startDayOfWeek = datenow.FirstDayOfWeek();

            var endDayOfWeek = datenow.LastDayOfWeek();
            var countsDownloadOfDay = resultDownloadOfUser.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).Count();
            var countsDownloadByWeek = resultDownloadOfUser.Where(m => m.CreatedDate >= startDayOfWeek && m.CreatedDate <= endDayOfWeek).Count();
            var countsDownloadOfChannelByDay = resultDownload.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).Count();
            var countsDownloadOfChannelByWeek = resultDownload.Where(m => m.CreatedDate >= startDayOfWeek && m.CreatedDate <= endDayOfWeek).Count();

            var resultUpload = _assetStore.Query();
            var resultUploadByUser = resultUpload.Where(m => m.UploadedUser == user);

            var countsUploadOfDay = resultUploadByUser.Where(m => m.UploadedDate.Value.Year == datenow.Year && m.UploadedDate.Value.Month == datenow.Month && m.UploadedDate.Value.Day == datenow.Day).Count();
            var countsUploadByWeek = resultUploadByUser.Where(m => m.UploadedDate >= startDayOfWeek && m.UploadedDate <= endDayOfWeek).Count();

            var countsUploadOfChannelByDay = resultUpload.Where(m => m.UploadedDate.Value.Year == datenow.Year && m.UploadedDate.Value.Month == datenow.Month && m.UploadedDate.Value.Day == datenow.Day).Count();
            var countsUploadOfChannelByWeek = resultUploadByUser.Where(m => m.UploadedDate >= startDayOfWeek && m.UploadedDate <= endDayOfWeek).Count();


            var model = new AssetDownnloadReportModel
            {
                DownloadedQuantityByDay= countsDownloadOfDay,
                DownloadedQuantityByWeek= countsDownloadByWeek,
                UploadedQuantityByDay= countsUploadOfDay,
                UploadedQuantityByWeek= countsUploadByWeek,
                DownloadedQuantityOfChannelByDay=countsDownloadOfChannelByDay,
                DownloadedQuantityOfChannelByWeek=countsDownloadOfChannelByWeek,
                UploadedQuantityOfChannelByDay=countsUploadOfChannelByDay,
                UploadedQuantityOfChannelByWeek=countsUploadOfChannelByWeek

            };

            return View(model);
         
        }


    }
}
