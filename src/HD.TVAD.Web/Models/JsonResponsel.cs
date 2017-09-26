using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class JsonResponse
	{
		public JsonResponse(string result,string message)
		{
			Result = result;
			Message = message;
		}
		public string Result { get; set; }
		public string Message { get; set; }
    }
}
