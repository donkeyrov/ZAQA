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
    public class GradingScheme
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GradingSchemeId { get; set; }

        public float FromRange { get; set; }

        public float ToRangev { get; set; }

        public string Description { get; set; }

        public string GradeColor { get; set; }
    }
}
