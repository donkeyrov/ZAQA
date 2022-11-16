using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ZAQA.SHARED
{
    /// <summary>
    /// 
    /// </summary>
    public class Role
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }
        [Required]
        public string Name { get; set; }
        [DefaultValue(true)]
        public bool View { get; set; }        
        [DefaultValue(false)]
        public bool Write { get; set; }
        [DefaultValue(false)]
        public bool Delete { get; set; }
        [DefaultValue(false)]
        public bool Company { get; set; }
        [DefaultValue(true)]
        public bool Department { get; set; }
        [DefaultValue(true)]
        public bool Active { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public List<RoleModule> RoleModules { get; set; }

    }
}
