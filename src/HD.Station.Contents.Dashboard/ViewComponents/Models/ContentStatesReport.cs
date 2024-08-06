using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Dashboard.ViewComponents.Models
{
    public class ContentStatesReport
    {
       public ObjectState? Obj1 { get; set; }
        public ObjectState? Obj2 { get; set; }
        public int NewsPendingMyApprove { get; set; }
        public int MediaPendingMyApprove { get; set; }

    }
    public class ObjectState
    {
        public int Complete { get; set; }
        public int Processing { get; set; }
        public int CompletePercent { get; set; }
        public int ProcessingPercent { get; set; }
        public int Total { get; set; }
        public ObjectState(int complete,int processing)
        {
            Complete = complete;
            Processing = processing;
            Total = complete + processing;
            SetPerCent(complete,processing, Total);


        }
        public void SetPerCent(int complete, int processing,int total)
        {
            if (total != 0)
            {
                CompletePercent = (int)Math.Round(((double)(100 * complete) / Total), 0);
                ProcessingPercent = (int)Math.Round(((double)processing / (double)Total) * 100);
            }
            else
            {
                CompletePercent = 0;
                ProcessingPercent = 0;

            }


        }
    }
    public class ContentReport
    {
        public string? Name { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string? State { get; set; }
    }
}
