using JobPostingBoard.Models;
using Microsoft.EntityFrameworkCore;

namespace JobPostingBoard.Data
{
    public class JobsDBContext : DbContext
    {
        public JobsDBContext(DbContextOptions<JobsDBContext> options) : base(options) 
        {

        }

        public DbSet<Jobs> Jobs { get; set; }
    }
}
