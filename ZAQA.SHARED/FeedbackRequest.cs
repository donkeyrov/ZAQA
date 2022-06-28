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
        public int AppraisalPeriodId { get; set; }
        public int CategoryId { get; set; }
        public int KpiId { get; set; }
        public int UserId { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }
        public string MessageRequest { get; set; }
        public string MessageFeedback { get; set; }
        public string RequestGuid { get; set; }
        public string Subject { get; set; }
        public string Link { get; set; }
        public bool Replied { get; set; }
        public DateTime DateReplied { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
