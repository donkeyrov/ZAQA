using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class SystemLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SystemLogId { get; set; }
        public DateTime LogDate { get; set; }
        public string LogType { get; set; }
        public string UserID { get; set; }
        public string ComputerID { get; set; }
        public string Source { get; set; }
        public string Process { get; set; }
        public string Data { get; set; }
    }
}
