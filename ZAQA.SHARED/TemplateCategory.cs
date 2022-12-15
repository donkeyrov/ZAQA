using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ZAQA.SHARED
{
    [Index(nameof(Name),IsUnique = true)]
    public class TemplateCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TemplateCategoryId { get; set; }
        public int TemplateId { get; set; }
        public string Name { get; set; }
        public string Details { get; set; }
        public string FeedbackTitle { get; set; }
        public int OrderNo { get; set; }
        /// <summary>
        /// Section type can be [Scores Summary,Training, Recommendation, Future Plan, Custom]
        /// </summary>
        public int Type { get; set; }
        [DefaultValue(false)]
        public bool FeedBack { get; set; }
        public float Weight { get; set; }
        [DefaultValue(false)]
        public bool Supervisor { get; set; }
        [DefaultValue(false)]
        public bool Senior { get; set; }
        [DefaultValue(false)]
        public bool Peer { get; set; }
        [DefaultValue(false)]
        public bool Junior { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Template Template { get; set; }
    }

    public enum SectionTypes
    {
        ScoresSummary,
        Training,
        Recommendation,
        FuturePlan,
        Custom
    }
}
