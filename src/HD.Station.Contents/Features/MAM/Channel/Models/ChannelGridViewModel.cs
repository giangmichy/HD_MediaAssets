using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class ChannelGridViewModel
    {
        public Guid Id { get; set; }
       
        public string Code { get; set; }
       
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public Guid? AgencyId { get; set; }
        public string? AgencyName { get; set; }
        public ChannelGridViewModel(Channel channel)
        {
            if(channel != null)
            {
                Id = channel.Id;
                Code = channel.Code;
                Name = channel.Name;
                Description = channel.Description;
                Disabled = channel.Disabled;
                AgencyId = channel.AgencyId;
                AgencyName = channel.Agency?.Name;
            }
        }
    }
}
