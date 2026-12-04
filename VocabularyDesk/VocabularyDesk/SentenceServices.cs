//SentenceServices.cs

using Fastenshtein;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using static System.Net.WebRequestMethods;
using static VocabularyDesk.Sentence;
using static VocabularyDesk.Vocabulary;


namespace VocabularyDesk {
    public class SentenceServices {

        private readonly IDbContextFactory<AppDbContext> dbFactory;
        private readonly ILogger<VocabServices> logger;

        public SentenceServices (IDbContextFactory<AppDbContext> dbFactory, ILogger<VocabServices> logger) {
            this.dbFactory = dbFactory;
            this.logger = logger;
        }


        
        //--- Helper DB-File ---
        public static async Task HelperDbSelection(string? dbFile, AppDbContext db) {
            if(dbFile != null) {
                if(dbFile != "Sera-db" && dbFile != "Shaane-db" && dbFile != "Yuna-db" && dbFile != "Wendy-db") throw new ArgumentException("Invalid Name",nameof(dbFile));
                db.Database.SetConnectionString($"Data Source=Data/{dbFile}.db");
            }
            await db.Database.MigrateAsync();
        }

        
        public async Task<(List<Sentence>? Data, string? Error)> LoadEntries(string? dbFile = null) {
            try{
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile,db);
                List<Sentence> entries = await db.Sentences.ToListAsync();
                return (entries,null);
            }catch (Exception ex){
                logger.LogError(ex, "Problem trying to load db.");
                return (null, "Problem trying to load db. Check Logs for Details. Was Username correct?");
            }
        }
        public async Task<(List<Sentence>? Data, string? Error)> LoadEntries(AppDbContext db) {
            try{
                List<Sentence> entries = await db.Sentences.ToListAsync();
                return (entries,null);
            }catch (Exception ex){
                logger.LogError(ex, "Problem trying to load db.");
                return (null, "Problem trying to load db. Check Logs for Details. Was Username correct?");
            }
        }

        




        public async Task<(bool Success, string? Error)> ChangeKnownStatus(int entryId, string? dbFile = null) {
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                var dbEntry = await db.Sentences.FindAsync(entryId);
                if(dbEntry == null) return (false, "Couldnt Find Entry in DB! Entry Id: " +entryId);
                dbEntry.KnownByUser = !dbEntry.KnownByUser;
                await db.SaveChangesAsync();
                return (true,null);
            } catch (Exception ex) {
                logger.LogError(ex, "Failed to change 'KnownByUser' Status! Entry Id: " +entryId);
                return (false,"Failed to change 'KnownByUser' Status! Entry Id: " +entryId);
            }
        }



        public async Task<string?> AddEntry(Sentence newEntry, string? dbFile = null) {
            if (newEntry == null) throw new ArgumentNullException(nameof(newEntry));
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                db.Sentences.Add(newEntry);
                await db.SaveChangesAsync();
                return null;
            } catch (Exception ex) {
                logger.LogError(ex, "Failed to add entry.");
                //return ex.ToString();
                return "Failed to add entry. Checks Logs for Details. Was name correct?";
            }
        }


        public async Task<(List<Sentence>? Data, String? Error)> FindInDb(string input, string? dbFile = null) {
            if (String.IsNullOrWhiteSpace(input)) return await LoadEntries(dbFile);
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                List<Sentence> entries = new List<Sentence>();
                var search = db.Sentences.Where(p => EF.Functions.Like(p.Text, "%" + input + "%"));
                //search = search.OrderBy(p => p.Lemma);
                entries.AddRange(await search.ToListAsync());
                if(entries.Count > 0) return (entries, null);
                return (null, "No entry found matching: " + input);
            } catch (Exception ex) {
                logger.LogError(ex, "Problem trying to find in db.");
                return (null, "Problem trying to find in db. Checks Logs for Details");
            }
        }

    }
}
