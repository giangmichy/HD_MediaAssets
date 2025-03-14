using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.Station.Contents.Models
{ 
    public class ConfirmDialogViewModel
    {
        [Required]
        public Guid Id { get; set; }

        public string? Message { get; set; }

        public string? Note { get; set; }
    }
}
