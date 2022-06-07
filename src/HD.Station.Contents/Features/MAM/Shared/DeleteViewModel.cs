using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.Shared {
    public class DeleteViewModel {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }
        public bool Authored { get; set; }
        public bool HasContent { get; set; }
    }
}
