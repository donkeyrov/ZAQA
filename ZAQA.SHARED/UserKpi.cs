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
        public int SupervisorId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int KeyPerformanceIndicatorId { get; set; }
        public int KeyPerformanceIndicatorActivitiesId { get; set; }
        public DateTime DateDelivered { get; set; }
        public int WeightedScoreSelf { get; set; }
        public int WeightedScoreSupervisor { get; set; }
        public int Status { get; set; }
        public string CommentSelf { get; set; }
        public string CommentSupervisor { get; set; }
        public string? Link1 { get; set; }
        public string? Link2 { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }

        public KeyPerformanceIndicator KeyPerformanceIndicator { get; set; }
        public KeyPerformanceIndicatorActivities KeyPerformanceIndicatorActivities { get; set; }
        public User User { get; set; }
        
    }
}
