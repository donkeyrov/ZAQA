using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class TemplateDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TemplateDetailId { get; set; }

        public int TemplateCategoryId { get; set; }

        public string Question { get; set; }
        public string SubQuestion { get; set; }

        public int OrderNo { get; set; }

        public float Weight { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        
    }
}
