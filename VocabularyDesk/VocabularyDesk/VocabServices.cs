//VocabServices.cs

using Fastenshtein;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using static System.Net.WebRequestMethods;
using static VocabularyDesk.Vocabulary;

namespace VocabularyDesk {
    public class VocabServices {

        private readonly IDbContextFactory<AppDbContext> dbFactory;
        private readonly ILogger<VocabServices> logger;

        public VocabServices (IDbContextFactory<AppDbContext> dbFactory, ILogger<VocabServices> logger) {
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

        //--- Helper Add if not in yet ---
        public static void AddIfNew(List<Vocabulary.Entry> entries, Vocabulary.Entry entry) {
            if (entries.FirstOrDefault(p => p.Id == entry.Id) == null)
                entries.Add(entry);
        }



        /*
        public async Task FixAllEntries(List<Vocabulary.Entry> entries, AppDbContext db) {
            foreach(var entry in entries) {
                if(entry.KnownByUser == null) entry.KnownByUser = true;
            }
            await db.SaveChangesAsync();
        }*/


        public async Task<(List<Vocabulary.Entry>? Data, string? Error)> LoadEntries(string? dbFile = null) {
            try{
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile,db);
                List<Vocabulary.Entry> entries = await db.Entries.ToListAsync();
                return (entries,null);
            }catch (Exception ex){
                logger.LogError(ex, "Problem trying to load db.");
                //return ex.ToString();
                return (null, "Problem trying to load db. Check Logs for Details. Was Name correct?");
            }
        }
        public async Task<(List<Vocabulary.Entry>? Data, string? Error)> LoadEntries(AppDbContext db) {
            try{
                List<Vocabulary.Entry> entries = await db.Entries.ToListAsync();
                return (entries,null);
            }catch (Exception ex){
                logger.LogError(ex, "Problem trying to load db.");
                //return ex.ToString();
                return (null, "Problem trying to load db. Check Logs for Details. Was Name correct?");
            }
        }

        




        public async Task<(bool Success, string? Error)> ChangeKnownStatus(int entryId, string? dbFile = null) {
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                var dbEntry = await db.Entries.FindAsync(entryId);
                if(dbEntry == null) return (false, "Couldnt Find Entry in DB! Entry Id: " +entryId);
                if(dbEntry.KnownByUser == null || dbEntry.KnownByUser == true) dbEntry.KnownByUser = false;
                else dbEntry.KnownByUser = true;
                await db.SaveChangesAsync();
                return (true,null);
            } catch (Exception ex) {
                logger.LogError(ex, "Failed to change 'KnownByUser' Status! Entry Id: " +entryId);
                return (false,"Failed to change 'KnownByUser' Status! Entry Id: " +entryId);
            }
        }



        public async Task<string?> AddEntry(Vocabulary.Entry newEntry, string? dbFile = null) {
            if (newEntry == null) throw new ArgumentNullException(nameof(newEntry));
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                db.Entries.Add(newEntry);
                await db.SaveChangesAsync();
                return null;
            } catch (Exception ex) {
                logger.LogError(ex, "Failed to add entry.");
                //return ex.ToString();
                return "Failed to add entry. Checks Logs for Details. Was name correct?";
            }
        }




        public async Task<(List<Vocabulary.Entry>? Data, String? Error)> FindInDb(string input, string? dbFile = null) {
            if (String.IsNullOrWhiteSpace(input)) return await LoadEntries(dbFile);
            try {
                await using var db = await dbFactory.CreateDbContextAsync();
                await HelperDbSelection(dbFile, db);
                List<Vocabulary.Entry> entries = new List<Vocabulary.Entry>();
                //Vocabulary.Entry? entry = await db.Entries.FirstOrDefaultAsync(p => p.Lemma == input);
                //if (entry != null) entries.Add(entry);
                //entries.AddRange(await db.Entries.Where(p => p.Lemma.Contains(input)).ToListAsync());
                var search = db.Entries.Where(p => EF.Functions.Like(p.Lemma, "%" + input + "%"));
                //search = db.Entries.Where(p => p.KnownByUser == false);
                search = search.OrderBy(p => p.Lemma);
                entries.AddRange(await search.ToListAsync());
                if(entries.Count > 0){
                    return (entries, null);
                } else {
                    await FuzzyFindInDb(input,entries,db);
                    if(entries.Count > 0) return (entries, null);
                }
                return (null, "No entry found matching: " + input);
            } catch (Exception ex) {
                logger.LogError(ex, "Problem trying to find in db.");
                //return ex.ToString();
                return (null, "Problem trying to find in db. Checks Logs for Details");
            }
        }





        public async Task FuzzyFindInDb(string input, List<Vocabulary.Entry> entries, AppDbContext db) {
            foreach (var entry in db.Entries) {
                string[] split = entry.Lemma.Split([',', ' ', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach(string word in split){
                    int distance = Levenshtein.Distance(input, word);
                    if (distance <= 2) {
                        AddIfNew(entries,entry);
                    }
                }
            }
            //if(entries.Count < 1) {
                foreach (var entry in db.Entries) {
                    string[] split = entry.Meaning.Split([',', ' ', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    foreach(string word in split){
                        int distance = Levenshtein.Distance(input, word);
                        if (distance <= 1) {
                            AddIfNew(entries,entry);
                        }
                    }
                }
            //}
        }


    }
}
