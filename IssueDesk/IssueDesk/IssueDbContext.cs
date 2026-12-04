
using Microsoft.EntityFrameworkCore;



namespace IssueDesk {

    internal class IssueDbContext : DbContext {

        public IssueDbContext(DbContextOptions<IssueDbContext> contextOptions)
            : base(contextOptions) {

        }

        public DbSet<Issue> Issues { get; set; }
        public DbSet<Note> Notes { get; set; }






    }

}
