using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Appraisal_Arch
    {
        public int AppraisalId { get; set; }

        public int UserId { get; set; }

        public string Description { get; set; }

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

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
