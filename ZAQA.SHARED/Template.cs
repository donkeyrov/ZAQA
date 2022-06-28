using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Index(nameof(Name),IsUnique = true)]
    public class Template
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TemplateId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        [DefaultValue(false)]
        public bool Supervisor { get; set; }
        
        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        
    }
}
