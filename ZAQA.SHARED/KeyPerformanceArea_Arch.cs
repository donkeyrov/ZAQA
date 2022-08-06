using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Keyless]
    public class KeyPerformanceArea_Arch
    {
        public int KeyPerformanceAreaId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int AppraisalPeriodId { get; set; }
        public int UserId { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
