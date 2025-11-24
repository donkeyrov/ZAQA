using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class TrainingAndDevelopment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrainingAndDevelopmentId { get; set; }
        public int AppraisalId { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int TemplateId { get; set; }
        public int CategoryId { get; set; }
        public string Weakness { get; set; }
        public string CorrectiveAction { get; set; }
        public string ReviewDate { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
