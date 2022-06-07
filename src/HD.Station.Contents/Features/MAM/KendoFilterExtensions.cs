using System;
using System.Collections.Generic;
using System.Text;
using Kendo.Mvc;

namespace HD.Station.Contents
{
    public static class KendoFilterExtensions
    {
        public static void ExcludeMember(this IList<IFilterDescriptor> filters, string member) {
            
            for (var i = filters.Count - 1; i >= 0; i--) {
                try
                {
                    if (filters[i].IsFilterForMember(member))
                    {
                        filters.RemoveAt(i);
                    }
                    else if (filters[i] is CompositeFilterDescriptor f)
                    {
                        f.FilterDescriptors.ExcludeMember(member);
                    }
                }
                catch (Exception) { }
            }
        }
        public static bool IsFilterForMember(this IFilterDescriptor filter, string member)
        {
            return filter is FilterDescriptor f && string.Equals(f.Member, member, StringComparison.OrdinalIgnoreCase);
        }
    }
}
