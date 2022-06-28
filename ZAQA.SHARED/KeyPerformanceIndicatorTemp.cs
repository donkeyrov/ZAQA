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
    public class KeyPerformanceIndicatorTemp
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KeyPerformanceIndicatorTempId { get; set; }

        public int UserId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public int KeyPerformanceAreaId { get; set; }

        public int ParentKpiId { get; set; }

        public int Type { get; set; }

        public float Target { get; set; }

        public float Weight { get; set; }

        public bool IsManual { get; set; }

        public int Status { get; set; }

        public int KpiId { get; set; }
        
    }
}
