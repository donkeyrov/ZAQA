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
    public class KeyPerformanceIndicator
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KeyPerformanceIndicatorId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public float Weight { get; set; }

        public int KeyPerformanceAreaId { get; set; }

        public bool IsGeneric { get; set; }

        public int BranchId { get; set; }

        public int DepartmentId { get; set; }

        public int SectionId { get; set; }

        public int PositionId { get; set; }
    }
}
