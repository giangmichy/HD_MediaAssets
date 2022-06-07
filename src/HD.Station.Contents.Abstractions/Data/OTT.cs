using System;
using System.Collections.Generic;
using System.Text;
using HD.Data;

namespace HD.Station.Contents.Data
{
	public class OTT : IIdentifiable<Guid>
    {
		public Guid Id { get; set; }
		public DateTimeOffset? StartDate { get; set; }
		public DateTimeOffset? EndDate { get; set; }
		public int RunsCount { get; set; }
		public bool Enabled { get; set; }
	}
}
