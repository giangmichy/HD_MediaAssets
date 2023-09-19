using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.HumanResource;
using Kendo.Mvc.UI;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class NewsSelectorModel
    {
        public Guid RundownId { get; set; }

        public Guid ContentId { get; set; }

        //public List<Guid?> SelectedContentIds { get; set; }

        public string KeyWord { get; set; }

        public int Order { get; set; }

        public int Skip { get; set; }

        public long BlockDuration { get; set; }

        public string BlockName { get; set; }

        public DataSourceResult Result { get; set; }

        public List<Content> CheckedContents { get; set; }

        public ContentSelectorFilter Filter { get; set; }

        public List<DropdownlistContentOption> Programmes { get; set; }

        public List<DropdownlistContentOption> Subjects { get; set; }

        public List<DropdownlistContentOption> Departments { get; set; }

        public List<Guid> ContentIds { get; set; }

        public Guid? ProgrammeGroupId { get; set; }

        public Guid BlockId { get; set; }

        public Dictionary<Guid, int> PlayedTime { get; set; }
        public Groups? DepartmentGroup { get; set; }
        public string? RundownName { get; set; }
    }
}
