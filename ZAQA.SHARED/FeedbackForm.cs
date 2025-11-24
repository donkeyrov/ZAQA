using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class FeedbackForm
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FeedbackFormId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public string UserCategory { get; set; }
        public string Link { get; set; }
        public int Status { get; set; }
        public int UserFeedbackId { get; set; }
        public DateTime FeedbackDate { get; set; }
        public int TemplateDetailId { get; set; }
        public string Comment { get; set; }
        public int Score { get; set; }
        public int FeedbackRequestId { get; set; }
        public User User { get; set; }
        public User UserFeedback { get; set; }
        public TemplateDetail TemplateDetail { get; set; }
        
    }
}
