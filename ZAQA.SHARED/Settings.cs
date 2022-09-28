using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Settings
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SettingsId { get; set; }
        public string BusinessName { get; set; }
        public byte[]? Logo { get; set; }
        public string Address { get; set; }
        public string Server { get; set; }
        public int MinKPIs { get; set; }
        public int MaxKPIs { get; set; }
        public bool AllowDiscussions { get; set; }
        public bool AllowNotifications { get; set; }
        public int NumberOfAppraisals { get; set; }
    }
}
