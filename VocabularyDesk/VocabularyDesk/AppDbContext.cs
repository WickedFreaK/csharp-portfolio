//AppDbContext.cs

using Microsoft.EntityFrameworkCore;


namespace VocabularyDesk {
    public class AppDbContext : DbContext {


        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) {
            }


        public DbSet<Vocabulary.Entry> Entries { get; set; }
        public DbSet<Sentence> Sentences { get; set; }


        ModelBuilder modelBuilder = new();
        // Collections of complex types must be mapped to JSON on relational providers.
        protected override void OnModelCreating(ModelBuilder modelBuilder) {            
            modelBuilder.Entity<Vocabulary.Entry>().ComplexCollection(d => d.Plurals, b => b.ToJson());
            modelBuilder.Entity<Vocabulary.Entry>().ComplexProperty(d => d.Present, b => b.ToJson());

            modelBuilder.Entity<Sentence>().HasMany(s => s.VocabularyEntries).WithMany();
        }


    }
}
