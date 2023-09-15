using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentSelectorFilter : ICloneable
    {
        public Guid? ProgrammeGroupId { get; set; }
        public Guid? DepartmentGroupId { get; set; }

        public string View { get; set; } = "list";

        public string? KeyWord { get; set; }

        public string Type { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;

        public string? Censorship { get; set; }

        public DateTimeOffset? CreateDate { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public Guid? ProgrammeId { get; set; }

        public Guid? SubjectId { get; set; }

        public Guid? DepartmentId { get; set; }
        public Guid? ChannelId { get; set; }
        public string UserName { get; set; }

        public List<Guid> CheckedContentIds { get; set; }

        public string Broadcasted { get; set; }

        public string SortName { get; set; }
        public bool? Accepted { get; set; }
        public bool? HasContentPayment { get; set; }
        public bool? ClearFilter { get; set; }
        public string SortType { get; set; } //asc or desc

        public object Clone() => MemberwiseClone();

        public ContentSelectorFilter SetSortName(string name)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.Page = 1;

            if (clone.SortName != name)
            {
                clone.SortType = null;
            }

            clone.SortName = name;
            if (string.IsNullOrEmpty(clone.SortType))
            {
                clone.SortType = "desc";
            }
            else
            {
                if (clone.SortType == "desc")
                {
                    clone.SortType = "asc";
                }
                else
                {
                    clone.SortType = null;
                }
            }
            return clone;
        }

        public ContentSelectorFilter SetView(string view)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.View = view;
            return clone;
        }

        public ContentSelectorFilter SetPage(int page)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.Page = page;
            return clone;
        }

        public ContentSelectorFilter SetPageSize(int pageSize)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.PageSize = pageSize;
            return clone;
        }

        public ContentSelectorFilter SetFilter(string keyword)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.KeyWord = keyword;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetUserName(string value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.UserName = value;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetCensorship(string value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.Censorship = value;
            clone.ClearFilter = true;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetProgrammeId(Guid? id = null)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.ProgrammeId = id;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetSubjectId(Guid? id = null)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.SubjectId = id;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetDepartmentId(Guid? id = null)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.DepartmentId = id;
            clone.DepartmentGroupId = null;
            clone.Page = 1;
            return clone;
        }
        public ContentSelectorFilter SetDepartmentGroupId(Guid? id = null)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.DepartmentGroupId = id;
            clone.DepartmentId = null;
            clone.Page = 1;
            return clone;
        }


        public ContentSelectorFilter SetCreateDate(DateTimeOffset? date)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.CreateDate = date;
            clone.Page = 1;
            return clone;
        }
        public ContentSelectorFilter SetStartDate(DateTimeOffset? date)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.StartDate = date;
            clone.Page = 1;
            return clone;
        }
        public ContentSelectorFilter SetEndDate(DateTimeOffset? date)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.EndDate = date;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetCheckedContentIds(List<Guid> value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.CheckedContentIds = value;
            return clone;
        }

        public ContentSelectorFilter SetBroadcasted(string value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.Broadcasted = value;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetAccepted(bool? value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.Accepted = value;
            clone.HasContentPayment = null;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetHasContentPayment(bool? value)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.HasContentPayment = value;
            clone.Accepted = null;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter SetChannelId(Guid? id = null)
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.ChannelId = id;
            clone.Page = 1;
            return clone;
        }

        public ContentSelectorFilter ClearAllFilter()
        {
            var clone = (ContentSelectorFilter)Clone();
            clone.UserName = null;
            clone.KeyWord = null;
            clone.ProgrammeId = null;
            clone.SubjectId = null;
            clone.CreateDate = null;
            clone.Censorship = null;
            clone.DepartmentId = null;
            clone.Accepted = null;
            clone.Page = 1;
            clone.StartDate = null;
            clone.EndDate = null;
            clone.ChannelId = null;
            clone.Broadcasted = null;
            clone.HasContentPayment = null;
            clone.ClearFilter = true;
            clone.DepartmentGroupId = null;
            return clone;
        }
    }
}
