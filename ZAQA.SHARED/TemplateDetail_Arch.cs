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

        public int TemplateCategoryId { get; set; }

        public string Question { get; set; }

        public int OrderNo { get; set; }

        public float Weight { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
