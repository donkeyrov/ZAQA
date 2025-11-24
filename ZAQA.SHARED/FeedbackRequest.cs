using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class FeedbackRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FeedbackRequestId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int SeniorNomineeId { get; set; }
        public int PeerNomineeId { get; set; }
        public int JuniorNomineeId { get; set; }
        public int Status { get; set; }
        public int SupervisorId { get; set; }
        public DateTime SupervisorApproveDate { get; set; }
        public int DirectorId { get; set; }
        public DateTime DirectorApproveDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public User User { get; set; }
    }
}
