using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Meeting
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MeetingId { get; set; }

        public int AppraisalPeriodId { get; set; }
        public int SupervisorId { get; set; }
        public int EmployeeId { get; set; }
        public string Subject { get; set; }
        public DateOnly MeetingDate { get; set; }
        public TimeOnly MeetingTime { get; set; }
        public string Agenda { get; set; }
        public string Summary { get; set; }
        public int StatusId { get; set; }
        public bool Closed { get; set; }
        public string Attachment1 { get; set; }
        public string Attachment2 { get; set; }
        public string Attachment3 { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
