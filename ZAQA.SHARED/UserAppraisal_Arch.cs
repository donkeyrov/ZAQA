using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class UserAppraisal_Arch
    {
        public int UserAppraisalId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserKpiId { get; set; }
        public float SelfRating { get; set; }
        public float SuervisorRating { get; set; }
        public float SelfScore { get; set; }
        public float SupervisorScore { get; set; }
        public string SelftComment { get; set; }
        public string SupervisorComment { get; set; }
    }
}
