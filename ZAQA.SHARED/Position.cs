using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Position
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PositionId { get; set; }

        public string Code { get; set; }

        public string ShortDesc { get; set; }

        public string LongDesc { get; set; }

        public int StatusId { get; set; }

        public int JobGradeId { get; set; }

        public int JobTitleId { get; set; }

        public string ManNumber { get; set; }

        public int ReportsToPosition { get; set; }

        public int Hierarchy { get; set; }
        public bool Hod { get; set; }
        public bool Ceo { get; set; }

        public JobGrade JobGrade { get; set; }
        public JobTitle JobTitle { get; set; }
        public Status Status { get; set; }
    }
}
