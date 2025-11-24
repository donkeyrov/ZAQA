using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class Template_Arch
    {
        public int TemplateId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }
        
        public bool Supervisor { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
