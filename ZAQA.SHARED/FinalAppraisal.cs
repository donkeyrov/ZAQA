using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class FinalAppraisal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FinalAppraisalId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int SupervisorId { get; set; }
        public int TemplateCategoryId { get; set; }
        public int TemplateDetailId { get; set; }
        public string? Question { get; set; }
        public string? SubQuestion { get; set; }
        public int OrderNo { get; set; }
        public int Type { get; set; }
        public string AnswerSelf { get; set; }
        public string AnswerSupervisor { get; set; }
        public float RatingSelf { get; set; }
        public float RatingSupervisor { get; set; }
        public string Color { get; set; }
        public int Weight { get; set; }
        public int Status { get; set; }
        public string? Link1 { get; set; }
        public string? Link2 { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime AppraisalDate { get; set; }
        public string SupervisorName { get; set; }
        public DateTime SupervisorDate { get; set; }
        public string HodName { get; set; }
        public DateTime HodDate { get; set; }
        public string CeoName { get; set; }
        public DateTime CeoDate { get; set; }
    }
}
