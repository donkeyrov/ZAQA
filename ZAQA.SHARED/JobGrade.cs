using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Index(nameof(Code),IsUnique = true)]
    public class JobGrade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobGradeId { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Description { get; set; }
        [DefaultValue(true)]
        public bool Active { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
    }
}
