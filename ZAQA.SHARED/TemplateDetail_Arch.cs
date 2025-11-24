using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class TemplateDetail_Arch
    {
        public int TemplateDetailId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int TemplateCategoryId { get; set; }

        public string? Question { get; set; }
        public string? SubQuestion { get; set; }

        public int OrderNo { get; set; }

        public int Type { get; set; }
        public string? Description { get; set; }
        public string? Formula { get; set; }
        public string? Weakness { get; set; }
        public string? CorrectiveAction { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? EmployeeComment { get; set; }
        public string? SupervisorComment { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
