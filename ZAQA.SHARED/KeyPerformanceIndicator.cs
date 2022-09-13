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

        public int? DepartmentId { get; set; }

        public int? SectionId { get; set; }

        public int PositionId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }

        public Branch Branch { get; set; }
        public Department Department { get; set; }
        public Section Section { get; set; }
        public Position Position { get; set; }
        public KeyPerformanceArea KeyPerformanceArea { get; set; }
    }
}
