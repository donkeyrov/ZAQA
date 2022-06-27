using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    /// <summary>
    /// Module represents a menu item in the application
    /// </summary>
    [Index(nameof(Name), IsUnique = true)]
    public class Module
    {
        /// <summary>
        /// Unique ID for each module
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModuleId { get; set; }
        /// <summary>
        /// Name of a module
        /// </summary>
        [Required]
        public string Name { get; set; }
        /// <summary>
        /// Parent module ID when menus are cascaded
        /// </summary>
        public int ParentModuleId { get; set; }
        /// <summary>
        /// Sub text to give further details about a menu item
        /// </summary>
        public string SubText { get; set; }
        /// <summary>
        /// Default target is "_Parent", can be changed to "_Blank" to open link in new tab
        /// </summary>
        public string Target { get; set; }
        /// <summary>
        /// URL of the menu item
        /// </summary>
        [DefaultValue("")]
        public string ModuleURL { get; set; }
        /// <summary>
        /// Indicated whether or not a menu itme is enabled
        /// </summary>
        [DefaultValue(true)]
        public bool Active { get; set; }
        /// <summary>
        /// Order number shows the positioning of the menu item
        /// </summary>
        public int Order { get; set; }
        /// <summary>
        /// Icon to be displayed on the menu, icon set used is fontowesome and bootstrap icons
        /// </summary>
        public string IconName { get; set; }
        /// <summary>
        /// Date when menu item is created
        /// </summary>
        public DateTime DateCreated { get; set; }
        /// <summary>
        /// User name of user who created the menu item
        /// </summary>
        public string CreatedBy { get; set; }
    }
}
