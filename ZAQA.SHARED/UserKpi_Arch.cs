using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class UserKpi_Arch
    {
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

        [NotMapped]
        public KeyPerformanceIndicator_Arch KeyPerformanceIndicator { get; set; }
        [NotMapped]
        public KeyPerformanceIndicatorActivities_Arch KeyPerformanceIndicatorActivities { get; set; }
        [NotMapped]
        public User User { get; set; }
    }
}
