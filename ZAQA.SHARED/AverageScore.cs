using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [NotMapped]
    public class AverageScore
    {
        public int AppraisalId { get; set; }
        public int UserId { get; set; }
        public int TemplateDetailId { get; set; }
        public int Score { get; set; }
    }
}
