using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Models
{
    public class ProgrammeGridViewModel : Programme
    {
        public string ChannelsName { get; set; }
        public string GenresName => string.Join(", ", ProgrammeGenres?.Select(a => a.Genre?.Name));
    }
}
