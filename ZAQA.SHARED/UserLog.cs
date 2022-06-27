using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class UserLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserLogId { get; set; }
        public string UserId { get; set; }
        public DateTime DateIn { get; set; }
        public string ComputerID { get; set; }
        public string PipeID { get; set; }
        public string BtnID { get; set; }
        public string FormType { get; set; }
    }
}
