using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class AppraisalPeriod_Arch
    {
        public int AppriasalPeriodId { get; set; }
        public string Description { get; set; }
        public DateOnly Start { get; set; }
        public DateOnly End { get; set; }
        public int Status { get; set; }
        public String AppliesTo { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
