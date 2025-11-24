using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Keyless]
    public class FeedbackForms_Arch
    {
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
    }
}
