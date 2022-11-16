using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    /// <summary>
    /// 
    /// </summary>
    [Index(nameof(ModuleId), nameof(RoleId), IsUnique = true)]
    public class RoleModule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleModuleId { get; set; }
        [Required]
        public int RoleId { get; set; }
        [Required]
        public int ModuleId { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }

        public Role Role { get; set; }
        public Module Module { get; set; }
    }
}
