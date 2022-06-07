using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.Station.Contents
{
    public enum ContentFilterProfile
    {
        [Display(Name = "All contents")]
        None = 0,
        [Display(Name = "Contents have files")]
        HasFiles = 1,
        [Display(Name = "Contents have lowres")]
        HasWebFile = 2,
        [Display(Name = "Contents without files")]
        NoFile = 3,
        [Display(Name = "My contents")]
        MyContent = 4,
        [Display(Name = "Contents are waiting for approval")]
        ApprovalPending = 5,
        [Display(Name = "Contents are waiting for approval by user")]
        ApprovalPendingByUser = 6,
        [Display(Name = "Censored contents")]
        Approved = 7,
        [Display(Name = "Accepted contents")]
        Accepted = 8,
        [Display(Name = "Rejected contents")]
        Rejected = 9,
        [Display(Name = "Contents are waiting for upload")]
        UploadPending = 10,
        [Display(Name = "Contents are requesting to delete")]
        DeletePending = 11,
    }
}
