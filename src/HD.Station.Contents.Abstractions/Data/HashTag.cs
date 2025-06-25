using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Data
{
    [IgnoreAudit]
    public class HashTag
    {
        [Key]
        public Guid Id { get; set; }
        public string? Title { get; set; }
    }
}
