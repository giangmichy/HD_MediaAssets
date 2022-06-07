using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using HD.Station.Security.Account.Models;
using HD.Station.Security.Data;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentUserInfoPart
    {
        public ContentUserInfoPart()
        {
        }

        public ContentUserInfoPart(Users users)
        {
            this.Id = users.Id;
            this.UserName = users.UserName;
        }
        public ContentUserInfoPart(UserViewModel userViewModel)
        {
            this.Id = userViewModel.Id;
            this.UserName = userViewModel.UserName;
        }
        public Guid Id { get; set; }
        public string UserName { get; set; }
    }
}
