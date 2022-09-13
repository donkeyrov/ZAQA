using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class UserKpi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserKpiId { get; set; }

        public int UserId { get; set; }

        public int KeyPerformanceIndicatorId { get; set; }

        public int SubKeyPerformanceIndicatorId { get; set; }

        public float Target { get; set; }

        public float Actual { get; set; }

        public float Weight { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }

        public KeyPerformanceIndicator KeyPerformanceIndicator { get; set; }
        public KeyPerformanceIndicator SubKeyPerformanceIndicator { get; set; }
    }
}
