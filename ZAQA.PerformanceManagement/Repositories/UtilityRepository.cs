using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using System.Diagnostics;
using ZAQA.PerformanceManagement.Data;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class UtilityRepository : IUtilityRepository
    {
        protected readonly ApplicationDbContext dbContext;

        public UtilityRepository(ApplicationDbContext db)
        {
            dbContext = db;
        }

        public bool Archive()
        {
            bool complete = false;

            try
            {
                string query = "";

                using (SqlConnection conn = new SqlConnection(dbContext.Database.GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    
                }
                complete = true;
            }
            catch (Exception ex)
            {
                complete = false;
            }

            return complete;
        }
    }
}
