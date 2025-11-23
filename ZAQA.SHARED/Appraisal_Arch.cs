using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Keyless]
    public class Appraisal_Arch
    {        
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int Status { get; set; }

        public float FinalScoreSelf { get; set; }

        public float FinalScoreSupervisor { get; set; }

        public float ConFinalScoreSelft { get; set; }

        public float ConFinalScoreSupervisor { get; set; }

        public float MidYearScoreSelf { get; set; }

        public float MidYearScoreSupervisor { get; set; }

        public float ConMidYearScoreSelf { get; set; }

        public float ConMidYearScoreSupervisor { get; set; }
    }
}
