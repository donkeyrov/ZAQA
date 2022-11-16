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
    [Index(nameof(UserId), nameof(RoleId), IsUnique = true)]
    public class UserRole
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserRoleId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int RoleId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public User User { get; set; }
        public Role Role { get; set; }
    }
}
