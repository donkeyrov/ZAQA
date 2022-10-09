using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class FeedbackForm
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FeedbackFormId { get; set; }
        public int AppraisalId { get; set; }
        public int UserId { get; set; }
        public string UserCategory { get; set; }
        public string Link { get; set; }
        public int Status { get; set; }
        public int UserFeedbackId { get; set; }
        public DateTime FeedbackDate { get; set; }
        public string QualityComment { get; set; }
        public int QualityScore { get; set; }
        public string FlexibleComment { get; set; }
        public int FlexibleScore { get; set; }
        public string InitiativeComment { get; set; }
        public int InitiativeScore { get; set; }
        public string DependableComment { get; set; }
        public int DependableScore { get; set; }
        public string InterpersonalComment { get; set; }
        public int InterpersonalScore { get; set; }
        public string DifficultComment { get; set; }
        public int DifficultScore { get; set; }
        public string IntegrityComment { get; set; }
        public int IntergrityScore { get; set; }
        public string TeamworkComment { get; set; }
        public int TeamworkScore { get; set; }
        public string ExcellenceComment { get; set; }
        public int ExcellenceScore { get; set; }
        public string ConfidentialityComment { get; set; }
        public int ConfidentialityScore { get; set; }
        public string CommitmentComment { get; set; }
        public int CommitmentScore { get; set; }
        public string CommunicationComment { get; set; }
        public int CommunicationScore { get; set; }
        public string ChangeComment { get; set; }
        public int ChangeScore { get; set; }
        public string UtilisationComment { get; set; }
        public int UtilisationScore { get; set; }
        public string DevelopedComment { get; set; }
        public int DevelopedScore { get; set; }

        public User User { get; set; }
        public User UserFeedback { get; set; }
        
    }
}
