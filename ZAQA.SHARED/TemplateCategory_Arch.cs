using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class TemplateCategory_Arch
    {
        public int TemplateCategoryId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int TemplateId { get; set; }
        public string Name { get; set; }
        public string Details { get; set; }
        public string FeedbackTitle { get; set; }
        public int OrderNo { get; set; }
        public int Type { get; set; }
        public bool FeedBack { get; set; }
        public float Weight { get; set; }
        [DefaultValue(false)]
        public bool Supervisor { get; set; }
        [DefaultValue(false)]
        public bool Senior { get; set; }
        [DefaultValue(false)]
        public bool Peer { get; set; }
        [DefaultValue(false)]
        public bool Junior { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
