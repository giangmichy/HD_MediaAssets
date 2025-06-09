using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.Contents.Features.MAM.Shared;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class HistoryContentViewModel
    {
        public HistoryContentViewModel()
        {

        }

        public HistoryContentViewModel(Content content)
        {
            this.ContentId = content.Id;
            this.ContentName = content.Name;
        }
        public Guid ContentId { get; set; }
        public string ContentName { get; set; }
        public string FilterText { get; set; }
        public List<SelectListItem> ContentHistoryType { get; set; } = EnumUtil.GetValues<ContentHistoryType>()
            .Where(a => a.HasCustomAttribute<DisplayAttribute>())
            .Select(a => new SelectListItem() { Text = a.GetDisplayName(), Value = a.IntValue().ToString() })
            .ToList();
        public Guid Id { get; set; }
        public string Code { get; set; }
    }

    public enum ContentHistoryType
    {
        [Display(Name = "Content Log")]
        ContentLog = 0,
        [Display(Name = "Content Audit")]
        Audit = 1,
        [Display(Name = "Asset downloaded")]
        AssetDownloaded = 2,
        //[Display(Name = "Content delete")]
        //ContentDelete = 3,
        [Display(Name = "Asset deleted")]
        AssetDeleted = 3,
        [Display(Name = "Content RunLog")]
        ContentRunLogs = 4,
        [Display(Name = "Mail Sent")]
        MailSent = 5,
    }
}
