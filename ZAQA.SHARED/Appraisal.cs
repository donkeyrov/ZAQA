using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Appraisal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
