//program.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

#pragma warning disable OPENAI001
using OpenAI.Responses;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using IssueDesk.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.NetworkInformation;
using OpenAI.Realtime;
using System.Runtime.CompilerServices;
using OpenAI.Embeddings;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IssueDesk{

    public class Program{

        public static string? openAiStandartModel;


        public static bool IsAiOn { get; private set; } = true;

        public static Dictionary<string, float[]> _knowledgebaseEmbeddings {get; private set;} = new Dictionary<string, float[]>();
        public static Dictionary<string,string> _knowledgebaseDokuments  {get; private set;} = new Dictionary<string,string>();



        // Main----------------------------------------------------------------------

        static void Main(string[] args){

            var builder = WebApplication.CreateBuilder(args);

            string knowledgeFolder = Path.Combine(builder.Environment.ContentRootPath,"KnowledgeSamples");



            // builder.Services.AddDbContextFactory<IssueDbContext>((options) => options.UseSqlite(builder.Configuration.GetConnectionString("IssueDesk")));
            builder.Services.AddDbContextFactory<IssueDbContext>(options => options.UseSqlite(builder.Configuration["ConnectionStrings:IssueDesk"]));

            builder.Services.AddOpenApi();

            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            builder.Services.AddScoped<IssueService>();

            //--- AI Client ---
            void InitializeBuilderAi(){
                string? openAiApiKey = builder.Configuration["OpenAi:ApiKey"];
                if(string.IsNullOrWhiteSpace(openAiApiKey)){
                    IsAiOn = false;
                    return;
                }
                openAiStandartModel = builder.Configuration["OpenAi:Model"] ?? throw new InvalidOperationException("OpenAI Model is missing.");
                ResponsesClient aiClient = new ResponsesClient(openAiApiKey);
                builder.Services.AddSingleton(aiClient);
                builder.Services.AddScoped<Ai>();
            }InitializeBuilderAi();

            //--- Embeddings ---
            void InitializeEmbeddings(){
                if(!IsAiOn) return;
                EmbeddingClient embeddingClient = new("text-embedding-3-small",builder.Configuration["OpenAi:ApiKey"]);
                builder.Services.AddSingleton(embeddingClient);
                builder.Services.AddScoped<Embeddings>();
            }InitializeEmbeddings();

            //--- APP ---
            var app = builder.Build();

            app.MapStaticAssets();
            app.UseAntiforgery();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            if(app.Environment.IsDevelopment()) app.MapOpenApi(); /// ??? Whats this ???

            
            //--- Create Knowledgebase Dictionary ---
            Dictionary<string, string> ReadFiles(){
                Dictionary<string, string> contents = new Dictionary<string, string>();
                string[] files = Directory.GetFiles(knowledgeFolder, "*.md");
                foreach(string file in files){
                    try {
                        contents.Add(Path.GetFileName(file), File.ReadAllText(file));
                    }catch(Exception ex){
                        Console.WriteLine(ex.Message);
                    }
                }
                Console.WriteLine($"Found {contents.Count} Files");
                foreach(var content in contents){
                    Console.WriteLine($"{content.Key}: {content.Value.Length} characters");
                }
                return contents;
            }_knowledgebaseDokuments = ReadFiles();

            //--- Map Get Embedding Dictionary---
            app.MapGet("/embedding-create", async (Embeddings embeddings) => {
                var result = await embeddings.CreateEmbeddingsDictionaryAsync(_knowledgebaseDokuments);
                if(result.Result == null) return Results.Problem(result.Error);
                _knowledgebaseEmbeddings = result.Result;
                string output = "";
                foreach(var embedding in _knowledgebaseEmbeddings){
                    output += ($"{embedding.Key}: {embedding.Value.Length}.");
                }
                return Results.Ok(output);
            });
            app.MapGet("/embedding-test/{userInput}", async (string userInput, Embeddings embeddings) => {
                var result = await embeddings.CheckAgainstKnowledgeBaseAsync(userInput);   
                string output = "";
                foreach(var x in result){
                    output += ($"{x.Value}: {x.Key}.");
                }
                return Results.Ok(output);
            });


            //--- Map Get ---
            app.MapGet("/", () => "IssueDesk is running");


            if (app.Environment.IsDevelopment()){app.MapGet("/notes", async (IssueDbContext db) => {return await db.Notes.ToListAsync();});}


            if (IsAiOn){
                app.MapGet("/ai-test", async (IssueService issueService) => {
                var result = await issueService.StartAiRandomTestAsync();
                if (result.Result == null) return Results.Problem(result.Error,statusCode: StatusCodes.Status502BadGateway);
                else return Results.Ok(result.Result);
                });

                app.MapPost("/issues/{issueId}/ai-analyse", async (int issueId, IssueService issueService) => {
                    var result = await issueService.StartAiAnalyseAsync(issueId);
                    if(result.Data == null) return Results.BadRequest(result.Error);
                    return Results.Ok(result.Data.AiSuggestion);
                });

            } else {
                app.MapGet("/ai-test", () => {
                    return Results.Problem("No OpenAiApiKey had been Provided",statusCode: StatusCodes.Status503ServiceUnavailable);
                    });

                app.MapPost("/issues/{issueId}/ai-analyse", (int issueId) => {
                    return Results.Problem("No OpenAiApiKey had been Provided",statusCode: StatusCodes.Status503ServiceUnavailable);
                    });
            }
            

            app.MapDelete("/issues/{issueId}/ai-analyse", async (int issueId, IssueService issueService) => {
                var result = await issueService.DeleteAiAlanyseAsync(issueId);
                if(result.Success == false) return Results.BadRequest(result.Error);
                return Results.NoContent();
            });


            app.MapPost("/issues/{issueId}/ai-analyse/accept", async (int issueId, IssueService issueService) => {       
                var result = await issueService.ApplyAiAnalyseAsync(issueId);
                if(result.Data == null) return Results.BadRequest(result.Error);
                return Results.Ok(result.Data);
            });


            app.MapGet("/issues", async (int? page, int? pageSize, IssueStatus? status, IssuePriority? priority, string? title, IssueService issueService) => {
                var (data, error) = await issueService.GetIssueListAsync(page, pageSize, status, priority, title);
                if (data == null) return Results.BadRequest(error);
                return Results.Ok(data);
            });


            app.MapGet("/issues/{issueId}", async (int issueId, IssueService issueService) => {
                var result = await issueService.GetIssueResponseByIdAsync(issueId);
                if(result.Data == null) return Results.NotFound(result.Error);
                return Results.Ok(result.Data);
            });
 

            app.MapPost("/issues", async (Dto.CreateIssueRequest request, IssueService issueService) => {
                var result = await issueService.PostNewIssueAsync(request);
                if (result.Data == null) return Results.BadRequest(result.Error);
                return Results.Created($"/issues/{result.Data.Id}",result.Data);
            }).Produces<Dto.IssueResponse>(StatusCodes.Status201Created).Produces(StatusCodes.Status400BadRequest);       


            app.MapPost("/issues/{id}/notes", async (int id, Dto.CreateNoteRequest request, IssueService issueService) => {
                var result = await issueService.AddNoteAsync(id, request);
                if (result.Data == null) return Results.BadRequest(result.Error);
                return Results.Ok(request.Note);
            });


            app.MapPut("/issues/{id}/status", async (int id,  Dto.ChangeStatusRequest request, IssueService issueService) => {
                var result = await issueService.ChangeIssueStatusAsync(id, request);
                if (result.Data == null) return Results.BadRequest(result.Error);
                return Results.Ok(result.Data.Status);
            });



            app.MapPut("/issues/{id}/priority", async (int id,  Dto.ChangePriorityRequest request, IssueService issueService) => {
                var result = await issueService.ChangeIssuePriorityAsync(id, request);
                if (result.Data == null) return Results.BadRequest(result.Error);
                return Results.Ok(result.Data.Priority);
            });

            app.MapDelete("/issues/{id}", async (int id, IssueService issueService) => {
                var result = await issueService.DeleteIssueAsync(id);
                if (result.Success == false) return Results.BadRequest(result.Error);
                return Results.NoContent();
            });

            app.Run();

        }


    }
}
