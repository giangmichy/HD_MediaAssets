using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class AccountInfoEditViewModel
    {
        public Guid Id { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }

        public string? Email { get; set; }
        public string? AccessKey { get; set; }
        [Required]
        public Guid ChannelId { get; set; }
        public AccountInfoEditViewModel()
        {

        }
        public AccountInfoEditViewModel(AccountInfo model)
        {
            if (model != null)
            {
                Id = model.Id;
                UserName = model.UserName;
                Password = model.Password;
                Email = model.Email;
                AccessKey = model.AccessKey;
                ChannelId = model.ChannelId;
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
