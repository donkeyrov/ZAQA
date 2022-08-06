using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class TemplateCategory_Arch
    {
        public int TemplateCategoryId { get; set; }

        public int TemplateId { get; set; }
        public string Name { get; set; }

        public int OrderNo { get; set; }
        /// <summary>
        /// Section type can be [Scores Summary,Training, Recommendation, Future Plan, Custom]
        /// </summary>
        public SectionTypes Type { get; set; }

        public float Weight { get; set; }
        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
