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
    [Index(nameof(Description),IsUnique = true)]
    [Index(nameof(Code), IsUnique = true)]
    public class Status
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StatusId { get; set; }
        [Required]
        public int Code { get; set; }
        [Required]
        public string Description { get; set; }
        [DefaultValue(true)]
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
    }
}
