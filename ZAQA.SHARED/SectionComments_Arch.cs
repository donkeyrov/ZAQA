using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Keyless]
    public class SectionComments_Arch
    {
        public int SectionCommentsId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int TemplateId { get; set; }
        public int CategoryId { get; set; }
        public string CommentSelf { get; set; }
        public string CommentSupervisor { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
