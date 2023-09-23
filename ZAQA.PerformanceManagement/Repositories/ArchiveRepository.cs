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
        public bool Archive()
        {
            bool done = false;

            try
            {
                using (SqlConnection conn = new SqlConnection( _context.Database.GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    
                    //AppraisalArches
                    cmd.CommandText = "insert into AppraisalArches([AppraisalId],[UserId],[Description],[StartDate],[EndDate],[Status], " +
                        " [FinalScoreSelf],[FinalScoreSupervisor],[ConFinalScoreSelft],[ConFinalScoreSupervisor],[MidYearScoreSelf], "+
                        " [MidYearScoreSupervisor],[ConMidYearScoreSelf],[ConMidYearScoreSupervisor]) "+
                        " select [AppraisalId],[UserId],[Description],[StartDate],[EndDate],[Status],[FinalScoreSelf],[FinalScoreSupervisor], " +
                        " [ConFinalScoreSelft],[ConFinalScoreSupervisor],[MidYearScoreSelf],[MidYearScoreSupervisor],"+
                        " [ConMidYearScoreSelf],[ConMidYearScoreSupervisor] from Appraisals";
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
                        " [CreatedDate]) select [FeedbackRequestId],[AppraisalId],[UserId],[SeniorNomineeId],[PeerNomineeId],[JuniorNomineeId],[Status]"+
                        " ,[SupervisorId],[SupervisorApproveDate],[DirectorId],[DirectorApproveDate],[CreatedBy],[CreatedDate] "+
                        " from FeedbackRequests";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from FeedbackRequests";
                    cmd.ExecuteNonQuery();

                    //KeyPerformanceAreaArches
                    cmd.CommandText = "insert into KeyPerformanceAreaArches([KeyPerformanceAreaId],[Name],[Description],[AppraisalPeriodId],[UserId],[Status],[CreatedBy],[CreatedDate] )"+
                        " select [KeyPerformanceAreaId],[Name],[Description],[AppraisalPeriodId],[UserId],[Status],[CreatedBy],[CreatedDate] from KeyPerformanceAreas";
                    cmd.ExecuteNonQuery();

                    //cmd.CommandText = "delete from KeyPerformanceAreas";
                    //cmd.ExecuteNonQuery();

                    //KeyPerformanceIndicatorActivities_Arches
                    cmd.CommandText = "insert into KeyPerformanceIndicatorActivities_Arches([KeyPerformanceIndicatorActivitiesId],[UserId],[KeyPerformanceIndicatorId],[PlannedActivity],[Description],[ExpectedOutcome]"+
                        " ,[PerformanceIndicator],[Weight],[PlannedDeliveryDate],[Status],[CreatedBy],[CreatedDate],[ApprovedBy],[ApprovedDate])"+ 
                        " select [KeyPerformanceIndicatorActivitiesId],[UserId],[KeyPerformanceIndicatorId],[PlannedActivity],[Description],[ExpectedOutcome]"+
                        " ,[PerformanceIndicator],[Weight],[PlannedDeliveryDate],[Status],[CreatedBy],[CreatedDate],[ApprovedBy],[ApprovedDate] "+
                        " from KeyPerformanceIndicatorActivities";
                    cmd.ExecuteNonQuery();

                    //cmd.CommandText = "delete from KeyPerformanceIndicatorActivities";
                    //cmd.ExecuteNonQuery();

                    //KeyPerformanceIndicatorArches
                    cmd.CommandText = "insert into KeyPerformanceIndicatorArches([KeyPerformanceIndicatorId],[Name],[Description],[Weight],[KeyPerformanceAreaId],[IsGeneric],[BranchId]"+
                        " ,[DepartmentId],[SectionId],[PositionId],[CreatedBy],[DateCreated])"+
                        " select [KeyPerformanceIndicatorId],[Name],[Description],[Weight],[KeyPerformanceAreaId],[IsGeneric],[BranchId]"+ 
                        " ,[DepartmentId],[SectionId],[PositionId],[CreatedBy],[DateCreated] from KeyPerformanceIndicators";
                    cmd.ExecuteNonQuery();

                    //cmd.CommandText = "delete from KeyPerformanceIndicators";
                    //cmd.ExecuteNonQuery();

                    //TemplateArches
                    //TemplateCategoryArches
                    //TemplateDetailArches

                    //UserAppraisalArches
                    cmd.CommandText = "insert into UserAppraisalArches([UserAppraisalId],[AppraisalId],[UserKpiId],[SelfRating],[SuervisorRating],[SelfScore],[SupervisorScore],[SelftComment]"+
                        " ,[SupervisorComment]) select [UserAppraisalId],[AppraisalId],[UserKpiId],[SelfRating],[SuervisorRating],[SelfScore],[SupervisorScore],[SelftComment] "+
                        " ,[SupervisorComment] from UserAppraisals";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from UserAppraisals";
                    cmd.ExecuteNonQuery();

                    //UserKpiArches
                    cmd.CommandText = "insert into UserKpiArches([UserKpiId],[UserId],[SupervisorId],[KeyPerformanceIndicatorId],[KeyPerformanceIndicatorActivitiesId],[DateDelivered] "+
                        " ,[WeightedScoreSelf],[WeightedScoreSupervisor],[Status],[CommentSelf],[CommentSupervisor],[Link1],[Link2],[CreatedBy],[DateCreated]) "+
                        " select [UserKpiId],[UserId],[SupervisorId],[KeyPerformanceIndicatorId],[KeyPerformanceIndicatorActivitiesId],[DateDelivered] "+
                        " ,[WeightedScoreSelf],[WeightedScoreSupervisor],[Status],[CommentSelf],[CommentSupervisor],[Link1],[Link2],[CreatedBy],[DateCreated] from UserKpis";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "delete from UserKpis";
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
