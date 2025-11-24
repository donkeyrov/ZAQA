using Microsoft.EntityFrameworkCore;
using ZAQA.PerformanceManagement.Data;
using System.Data.SqlClient;

namespace ZAQA.PerformanceManagement.Repositories
{
    
    public class ArchiveRepository : IArchiveRepository
    {
        private readonly ApplicationDbContext _context;
        public ArchiveRepository(ApplicationDbContext db)
        {
            _context = db;
        }
        public bool Archive(int appraisalPeriodId = 0)
        {
            bool done = false;

            try
            {
                using (SqlConnection conn = new SqlConnection( _context.Database.GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();

                    //Final Appraisal Arches
                    cmd.CommandText = "INSERT INTO [FinalAppraisalArches]([FinalAppraisalId],[AppraisalId],[UserId],[SupervisorId],[TemplateCategoryId],[Question],[SubQuestion],[OrderNo],[Type] "+
                        ",[AnswerSelf],[AnswerSupervisor],[RatingSelf],[RatingSupervisor],[Color],[Weight],[Status],[Link1],[Link2],[CreatedBy]"+
                        ",[CreatedDate],[TemplateDetailId],[AppraisalPeriodId])" +
                        " SELECT [FinalAppraisalId],[AppraisalId],[UserId],[SupervisorId],[TemplateCategoryId],[Question],[SubQuestion],[OrderNo],[Type] "+
                        ",[AnswerSelf],[AnswerSupervisor],[RatingSelf],[RatingSupervisor],[Color],[Weight],[Status],[Link1],[Link2],[CreatedBy] "+
                        ",[CreatedDate],[TemplateDetailId],[AppraisalPeriodId] FROM [FinalAppraisals]";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from FinalAppraisals";
                    cmd.ExecuteNonQuery();

                    //AppraisalArches
                    cmd.CommandText = "insert into AppraisalArches([AppraisalId],[UserId],[Description],[StartDate],[EndDate],[Status], " +
                        " [FinalScoreSelf],[FinalScoreSupervisor],[ConFinalScoreSelft],[ConFinalScoreSupervisor],[MidYearScoreSelf], "+
                        " [MidYearScoreSupervisor],[ConMidYearScoreSelf],[ConMidYearScoreSupervisor],[AppraisalPeriodId]) " +
                        " select [AppraisalId],[UserId],[Description],[StartDate],[EndDate],[Status],[FinalScoreSelf],[FinalScoreSupervisor], " +
                        " [ConFinalScoreSelft],[ConFinalScoreSupervisor],[MidYearScoreSelf],[MidYearScoreSupervisor],"+
                        " [ConMidYearScoreSelf],[ConMidYearScoreSupervisor],[AppraisalPeriodId] from Appraisals";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from Appraisals";
                    cmd.ExecuteNonQuery();

                    //AppraisalPeriodArches
                    cmd.CommandText = "insert into AppraisalPeriodArches([AppriasalPeriodId],[Description],[Start],[End],[Status],[AppliesTo],[CreatedBy],[CreatedDate]) "+
                                " select [AppriasalPeriodId],[Description],[Start],[End],[Status],[AppliesTo],[CreatedBy],[CreatedDate] from AppraisalPeriods";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from AppraisalPeriods";
                    cmd.ExecuteNonQuery();

                    //FeedbackRequestArches
                    cmd.CommandText = "insert into FeedbackRequestArches([FeedbackRequestId],[AppraisalId],[UserId],[SeniorNomineeId],[PeerNomineeId],"+
                        " [JuniorNomineeId],[Status],[SupervisorId],[SupervisorApproveDate],[DirectorId],[DirectorApproveDate],[CreatedBy],"+
                        " [CreatedDate],[AppraisalPeriodId]) select [FeedbackRequestId],[AppraisalId],[UserId],[SeniorNomineeId],[PeerNomineeId],[JuniorNomineeId],[Status]" +
                        $" ,[SupervisorId],[SupervisorApproveDate],[DirectorId],[DirectorApproveDate],[CreatedBy],[CreatedDate],'{appraisalPeriodId}' "+
                        " from FeedbackRequests";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from FeedbackRequests";
                    cmd.ExecuteNonQuery();
                    
                    //cmd.CommandText = "delete from KeyPerformanceAreas";
                    //cmd.ExecuteNonQuery();

                    //KeyPerformanceIndicatorActivities_Arches
                    cmd.CommandText = "insert into KeyPerformanceIndicatorActivities_Arches([KeyPerformanceIndicatorActivitiesId],[UserId],[KeyPerformanceIndicatorId],[PlannedActivity],[Description],[ExpectedOutcome]"+
                        " ,[PerformanceIndicator],[Weight],[PlannedDeliveryDate],[Status],[CreatedBy],[CreatedDate],[ApprovedBy],[ApprovedDate],[AppraisalPeriodId])" + 
                        " select [KeyPerformanceIndicatorActivitiesId],[UserId],[KeyPerformanceIndicatorId],[PlannedActivity],[Description],[ExpectedOutcome]"+
                        $" ,[PerformanceIndicator],[Weight],[PlannedDeliveryDate],[Status],[CreatedBy],[CreatedDate],[ApprovedBy],[ApprovedDate],'{appraisalPeriodId}' "+
                        " from KeyPerformanceIndicatorActivities";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "update KeyPerformanceIndicatorActivities set status='0'";
                    cmd.ExecuteNonQuery();

                    //KeyPerformanceIndicatorArches
                    cmd.CommandText = "insert into KeyPerformanceIndicatorArches([KeyPerformanceIndicatorId],[Name],[Weight],[BranchId]"+
                        " ,[DepartmentId],[SectionId],[PositionId],[CreatedBy],[DateCreated],[AppraisalPeriodId])" +
                        " select [KeyPerformanceIndicatorId],[Name],[Weight],[BranchId]"+ 
                        $" ,[DepartmentId],[SectionId],[PositionId],[CreatedBy],[DateCreated],'{appraisalPeriodId}' from KeyPerformanceIndicators";
                    cmd.ExecuteNonQuery();

                    //cmd.CommandText = "delete from KeyPerformanceIndicators";
                    //cmd.ExecuteNonQuery();

                    //TemplateArches
                    //TemplateCategoryArches
                    //TemplateDetailArches

                    //UserAppraisalArches
                    cmd.CommandText = "insert into UserAppraisalArches([UserAppraisalId],[AppraisalId],[UserKpiId],[SelfRating],[SuervisorRating],[SelfScore],[SupervisorScore],[SelftComment]"+
                        " ,[SupervisorComment],[AppraisalPeriodId]) select [UserAppraisalId],[AppraisalId],[UserKpiId],[SelfRating],[SuervisorRating],[SelfScore],[SupervisorScore],[SelftComment] " +
                        $" ,[SupervisorComment],'{appraisalPeriodId}' from UserAppraisals";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from UserAppraisals";
                    cmd.ExecuteNonQuery();

                    //UserKpiArches
                    cmd.CommandText = "insert into UserKpiArches([UserKpiId],[UserId],[SupervisorId],[KeyPerformanceIndicatorId],[KeyPerformanceIndicatorActivitiesId],[DateDelivered] "+
                        " ,[WeightedScoreSelf],[WeightedScoreSupervisor],[Status],[CommentSelf],[CommentSupervisor],[Link1],[Link2],[CreatedBy],[DateCreated],[AppraisalPeriodId]) " +
                        " select [UserKpiId],[UserId],[SupervisorId],[KeyPerformanceIndicatorId],[KeyPerformanceIndicatorActivitiesId],[DateDelivered] "+
                        $" ,[WeightedScoreSelf],[WeightedScoreSupervisor],[Status],[CommentSelf],[CommentSupervisor],[Link1],[Link2],[CreatedBy],[DateCreated],'{appraisalPeriodId}' from UserKpis";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from UserKpis";
                    cmd.ExecuteNonQuery();

                    //feedback forms
                    cmd.CommandText = " INSERT INTO [FeedbackFormsArches]([FeedbackFormId],[AppraisalId],[UserId],[UserCategory],[Link],[Status],[UserFeedbackId],[FeedbackDate],[TemplateDetailId],[Comment],[Score],[FeedbackRequestId],[AppraisalPeriodId])  " +
                                      $" SELECT [FeedbackFormId],[AppraisalId],[UserId],[UserCategory],[Link],[Status],[UserFeedbackId],[FeedbackDate],[TemplateDetailId],[Comment],[Score],[FeedbackRequestId],'{appraisalPeriodId}' " +
                                      " FROM [FeedbackForms]";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from FeedbackForms";
                    cmd.ExecuteNonQuery();

                    //ARCHIVE COMMENTS
                    cmd.CommandText = " INSERT INTO [CommentArches]([CommentId], [AppraisalId], [EmployeeKPIId], [FeedbackId], [Commet], [EmployeeCreated], [SupervisorCreated] " +
                                      ", [EmployeeRead], [SupervisorRead], [DateCreated], [CreatedBy], [Module],[UserId],[AppraisalPeriodId]) " +
                                      " SELECT[CommentId],[AppraisalId],[EmployeeKPIId],[FeedbackId],[Commet],[EmployeeCreated],[SupervisorCreated],[EmployeeRead] "+
                                      $" ,[SupervisorRead],[DateCreated],[CreatedBy],[Module],[UserId],'{appraisalPeriodId}' FROM [Comments]";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from Comments";
                    cmd.ExecuteNonQuery();

                    //ARCHIVE SECTION COMMENTS
                    cmd.CommandText = " INSERT INTO [SectionCommentsArches]([SectionCommentsId],[AppraisalId],[UserId],[TemplateId],[CategoryId],[CommentSelf],[CommentSupervisor],"+
                                      "[Status],[CreatedBy],[CreatedDate],[AppraisalPeriodId])  " +
                                      $" SELECT [SectionCommentsId],[AppraisalId],[UserId],[TemplateId],[CategoryId],[CommentSelf],[CommentSupervisor],[Status],[CreatedBy],[CreatedDate],'{appraisalPeriodId}' "+
                                      "  FROM [SectionComments]";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from SectionComments";
                    cmd.ExecuteNonQuery();

                    //ARCHIVE TRAINING AND DEVELOPMENT
                    cmd.CommandText = " INSERT INTO [TrainingAndDevelopmentArches]([TrainingAndDevelopmentId],[AppraisalId],[UserId],[TemplateId],[CategoryId],[Weakness],[CorrectiveAction] "+
                                      " ,[ReviewDate],[Status],[CreatedBy],[CreatedDate],[AppraisalPeriodId]) " +
                                      " SELECT [TrainingAndDevelopmentId],[AppraisalId],[UserId],[TemplateId],[CategoryId],[Weakness],[CorrectiveAction] "+
                                      $" ,[ReviewDate],[Status],[CreatedBy],[CreatedDate],'{appraisalPeriodId}' FROM [TrainingAndDevelopments]";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from TrainingAndDevelopments";
                    cmd.ExecuteNonQuery();

                    //CLEAR EMAIL NOTIFICATION
                    cmd.CommandText = "delete from Mails";
                    cmd.ExecuteNonQuery();

                    cmd.Dispose();
                    conn.Close();
                    conn.Dispose();
                }

                done = true;
            }
            catch (Exception ex)
            {
                done = false;
            }
            
            return done;
        }
    }
}
