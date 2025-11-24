using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Comment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommentId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public string Module { get; set; }
        public int UserId { get; set; }
        public int EmployeeKPIId { get; set; }
        public int FeedbackId { get; set; }
        public string Commet { get; set; }
        public bool EmployeeCreated { get; set; }
        public bool SupervisorCreated { get; set; }
        public bool EmployeeRead { get; set; }
        public bool SupervisorRead { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
    }
}
