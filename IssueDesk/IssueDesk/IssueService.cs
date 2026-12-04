
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using IssueDesk.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.NetworkInformation;
using IssueDesk;
using static IssueDesk.Dto;
using static IssueDesk.Ai;


namespace IssueDesk {

    internal class IssueService {

        private readonly IDbContextFactory<IssueDbContext> _dbFactory;
        internal readonly ILogger<IssueService> logger;
        internal readonly Ai? ai;
        
        public IssueService(IDbContextFactory<IssueDbContext> dbFactory, ILogger<IssueService> logger, Ai? ai = null ) {
            this._dbFactory = dbFactory;
            this.logger  = logger;
            this.ai = ai;
        }


        // --- Helper Issue-Class To DtoIssueReponse-Class
        internal static Dto.IssueResponse IssueToDtoIssueReponse(Issue issue) {
            Dto.IssueResponse response = new () {
            Id = issue.Id,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Priority = issue.Priority,
            Notes = issue.Notes.Select((note) => new Dto.NoteResponse { Id = note.Id, Text = note.Text }).ToList()
            };  
            if(issue.AiIssueAnalysisJson != null) response.AiSuggestion = JsonSerializer.Deserialize<Ai.IssueAnalysis>(issue.AiIssueAnalysisJson);
            return response;
        }

        // --- Helper FindIssueByIdAsync
        internal static async Task<Issue?> FindIssueByIdAsync(int id, bool includeNotes, IssueDbContext db){ 
            Issue? issue = await db.Issues.FindAsync(id);
            if (issue == null) return null;
            if (includeNotes) issue.Notes = await db.Notes.Where(note => note.IssueId == id).ToListAsync();
            return issue;
        }

        
        // GetIssueListAsync----------------------------------------------------------------------

        internal async Task<(Dto.IssueListPageResponse? Data, string? Error)> GetIssueListAsync (int? page, int? pageSize, IssueStatus? status, IssuePriority? priority, string? title) {
            
            await using var db = await _dbFactory.CreateDbContextAsync();

            var query = db.Issues.AsQueryable();
                            
            if (!string.IsNullOrWhiteSpace(title)) query = query.Where(issue => issue.Title.Contains(title));
            if (status != null) query = query.Where(issue => issue.Status == status);
            if (priority != null) query = query.Where(issue => issue.Priority == priority);

            int actualPage = page ?? 1;
            int actualPageSize = pageSize ?? 5;
            if (actualPage < 1) return (null,"page must be at least 1");
            if (actualPageSize < 1 || actualPageSize > 100) return (null,"pageSize must be between 1 and 100");

            int totalCount = await query.CountAsync();

            query = query.OrderBy(o => o.Id);
            query = query.Skip((actualPage-1) * actualPageSize).Take(actualPageSize);


            List<Dto.IssueListResponse> issuesListResponse  = await query.Select((issue) => new Dto.IssueListResponse { Id = issue.Id, Title = issue.Title, Status = issue.Status, Priority = issue.Priority }).ToListAsync(); 
                
            Dto.IssueListPageResponse? issueListPageResponse =  new Dto.IssueListPageResponse {
                CurrentPage = actualPage,
                PageTotal = (int)Math.Ceiling((double)totalCount / actualPageSize),
                IssuesPerPage = actualPageSize,
                IssueTotal = totalCount,
                Response = issuesListResponse
            };
            return (issueListPageResponse,null);
        }
        // ----------------------------------------------------------------------


        internal async Task<(Dto.IssueResponse? Data, string? Error)> GetIssueResponseByIdAsync (int issueId) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            Issue? issue = await FindIssueByIdAsync(issueId, true, db);
            if(issue == null) return (null,"Id not found Issue: " + issueId);           
            return (IssueToDtoIssueReponse(issue),null);
        }

        // ----------------------------------------------------------------------



        internal async Task<(Dto.IssueResponse? Data, string? Error)> PostNewIssueAsync (Dto.CreateIssueRequest request) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description)) return (null, "title and decription cant be empty");
            if (!Enum.IsDefined(typeof(IssuePriority), request.Priority)){
                logger.LogWarning("Rejected issue creation with invalid priority {Priority}",request.Priority);
                return (null,"Priority value doent exist. Select valid Priority");
            }
            Issue issueNew = new Issue { Title = request.Title, Description = request.Description, Priority = request.Priority};
            db.Issues.Add(issueNew);
            await db.SaveChangesAsync();
            logger.LogInformation("Created issue {IssueId} with priority {Priority}.",issueNew.Id,issueNew.Priority);
            return ( await GetIssueResponseByIdAsync(issueNew.Id));
        }

        // ----------------------------------------------------------------------

        internal async Task<(Dto.IssueResponse? Data, string? Error)> AddNoteAsync (int id, Dto.CreateNoteRequest request) {
                await using var db = await _dbFactory.CreateDbContextAsync();
                if (string.IsNullOrWhiteSpace(request.Note)) return (null,"note cant be empty");
                if (await FindIssueByIdAsync(id, false, db) is Issue issue){
                    db.Notes.Add (new Note { IssueId = issue.Id, Text = request.Note });
                    await db.SaveChangesAsync();
                    logger.LogInformation("Created new note in issue #{IssueId}.",issue.Id);
                    return await GetIssueResponseByIdAsync(issue.Id);
                }else return (null,"Id not found Issue: " + id); 
            }

        // ----------------------------------------------------------------------

        internal async Task<(Dto.IssueResponse? Data, string? Error)> ChangeIssueStatusAsync (int id,  Dto.ChangeStatusRequest request) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            if (!Enum.IsDefined(typeof(IssueStatus), request.Status)) return (null,"invalid IssueStatus");
            if (await FindIssueByIdAsync(id, false, db) is Issue issue){
                var oldStatus = issue.Status;
                issue.Status = request.Status;
                await db.SaveChangesAsync();
                logger.LogInformation("Changed status of Issue: #{IssueId} from: {oldStatus} to: {newStatus}.",issue.Id,oldStatus,issue.Status);
                return await GetIssueResponseByIdAsync(issue.Id);
            }else return (null,"Id not found Issue: " + id); 
        }

        // ----------------------------------------------------------------------

        internal async Task<(Dto.IssueResponse? Data, string? Error)> ChangeIssuePriorityAsync (int id,  Dto.ChangePriorityRequest request) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            if (!Enum.IsDefined(typeof(IssuePriority), request.Priority)) return (null,"invalid IssuePriority");
            if (await FindIssueByIdAsync(id, false, db) is Issue issue){
                var oldPrio = issue.Priority;
                issue.Priority = request.Priority;
                await db.SaveChangesAsync();
                logger.LogInformation("Changed priority of Issue: #{IssueId} from: {oldStatus} to: {newStatus}.",issue.Id,oldPrio,issue.Priority);
                return await GetIssueResponseByIdAsync(issue.Id);
            }else return (null,"Id not found Issue: " + id); 
        }

        // ----------------------------------------------------------------------

        internal async Task<(bool Success, string? Error)> DeleteIssueAsync (int id) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            if (await FindIssueByIdAsync(id, false, db) is Issue issue){
                db.Remove(issue);
                await db.SaveChangesAsync();
                logger.LogInformation("Deleted Issue: #{IssueId}.",id);
                return (true,null);
            }else return (false,"Id not found Issue: " + id);
        }

        // ----------------------------------------------------------------------

        internal async Task<(bool Success, string? Error)> DeleteAiAlanyseAsync (int issueId) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            Issue? issue = await FindIssueByIdAsync(issueId, false, db);
            if(issue == null) return (false,"Id not found Issue: " + issueId);
            if(issue.AiIssueAnalysisJson == null) return (false,"No ai-analyse found in issue #" + issueId);
            issue.AiIssueAnalysisJson = null;
            await db.SaveChangesAsync();
            logger.LogInformation("Removed ai-analyse from Issue: #" +issueId);
            return (true,null);
        }

        // ----------------------------------------------------------------------

        internal async Task<(Dto.IssueResponse? Data, string? Error)> ApplyAiAnalyseAsync (int issueId) {
            await using var db = await _dbFactory.CreateDbContextAsync();
            Issue? issue = await FindIssueByIdAsync(issueId, false, db);
            if(issue == null) return (null,"Id not found Issue: " + issueId);
            if(issue.AiIssueAnalysisJson == null) return (null,"No ai-analyse found in issue #" + issueId);
            Ai.IssueAnalysis issueAnalysis = JsonSerializer.Deserialize<Ai.IssueAnalysis>(issue.AiIssueAnalysisJson)!;
            if (Enum.IsDefined(typeof(IssuePriority), issueAnalysis.SuggestedPriority)) issue.Priority = issueAnalysis.SuggestedPriority;
            //issue.Description = issueAnalysis.Summary ?? issue.Description;
            issue.AiIssueAnalysisJson = null;
            await db.SaveChangesAsync();
            logger.LogInformation("Applied ai-analyse to Issue: #" +issueId);
            return await GetIssueResponseByIdAsync(issue.Id);
        }

        // AI DEPENDEND----------------------------------------------------------------------

        internal async Task<(string? Result, string? Error)> StartAiRandomTestAsync() {
            if (ai == null) return (null,"No OpenAiApiKey had been Provided. Please add a check in the calling function");
            string? result = await ai.AiTestAsync();
            if (result == null) return (null, "ai.AiTestAsync returned null");
            else return (result,null);
            }

        internal async Task<(Dto.IssueResponse? Data, string? Error)> StartAiAnalyseAsync (int issueId,bool involveKnowledgebase = false) {
            if (ai == null) return (null,"No OpenAiApiKey had been Provided. Please add a check in the calling function");
            await using var db = await _dbFactory.CreateDbContextAsync();
            Issue? issue = await FindIssueByIdAsync(issueId, true, db);
            if(issue == null) return (null,"Id not found Issue: " + issueId);
            Dto.IssueResponse issueResponse = IssueToDtoIssueReponse(issue);
            Ai.IssueAnalysis? issueAnalysis = await ai.AiAnalyseIssueAsync(issueResponse, involveKnowledgebase);
            if(issueAnalysis == null) return (null,"AiAnalyseIssueAsync returned null. Potential Problems, Serialization Issue or AI Model error. Check Logs for Details");
            try {
                issue.AiIssueAnalysisJson = JsonSerializer.Serialize(issueAnalysis);
            } catch (Exception ex) {
                logger.LogError(ex, "JsonSerialize of issueAnalysis Issue {IssueId} failed. issueAnalysis content:\n{issueAnalysis}", issue.Id, issueAnalysis.ToString());
                return (null,"JsonSerialize of issueAnalysis failed.");
            }
            await db.SaveChangesAsync();
            issueResponse = IssueToDtoIssueReponse(issue);
            return (issueResponse,null);
            }

        // ----------------------------------------------------------------------



    }
}
