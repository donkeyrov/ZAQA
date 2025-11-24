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
    public class KeyPerformanceIndicatorActivities
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KeyPerformanceIndicatorActivitiesId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int KeyPerformanceIndicatorId { get; set; }

        public string PlannedActivity { get; set; }

        public string Description { get; set; }

        public string ExpectedOutcome { get; set; }

        public string PerformanceIndicator { get; set; }

        public float Weight { get; set; }

        public DateTime PlannedDeliveryDate { get; set; }
   
        public int Status { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public User User { get; set; }
        public KeyPerformanceIndicator KeyPerformanceIndicator { get; set; }

    }
}
