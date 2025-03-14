using HD.Station.ComponentModel.DataAnnotations;
using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Models
{
    public class AccountInfoViewModel
    {
        public Guid Id { get; set; }
        [GridDisplay]
        [Display]
        public string UserName { get; set; }
        [GridDisplay]
        [Display]
        public string Password { get; set; }
        [GridDisplay]
        [Display]
        public string? Email { get; set; }
        [GridDisplay]
        [Display]
        public string? AccessKey { get; set; }
        public Guid ChannelId { get; set; }
        [GridDisplay]
        [Display]
        public string ChannelName { get; set; }

        public AccountInfoViewModel(AccountInfo model)
        {
            if(model != null)
            {
                Id = model.Id;
                UserName = model.UserName;
                Password = model.Password;
                Email = model.Email;
                AccessKey = model.AccessKey;
                ChannelId = model.ChannelId;
                ChannelName = model.Channel?.Name;
            }
        }

        public AccountInfo ToModel()
        {
            var model = new AccountInfo
            {
                Id = Id,
                UserName = UserName,
                Password = Password,
                Email = Email,
                AccessKey = AccessKey,
                ChannelId = ChannelId
            };
            
            return model;
        }
    }
}
