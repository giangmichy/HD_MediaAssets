using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Data
{
    public class Agency
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }
        public string? Logo { get; set; }
        public string? LogoPublished { get; set; }
        public string? Logo1 { get; set; }
        public string? Logo2 { get; set; }
        public Guid? JobTemplateId { get; set; }

        public bool Disabled { get; set; }
    }
}
