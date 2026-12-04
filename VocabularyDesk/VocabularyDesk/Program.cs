//Program.cs

using Microsoft.EntityFrameworkCore;
using OpenAI.Responses;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using VocabularyDesk.Components;
#pragma warning disable OPENAI001



namespace VocabularyDesk {

    internal class Program {


        
        internal static async Task Main(string[] args) {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            //--- AI Client ---
            void InitializeBuilderAi(){
                string key = builder.Configuration["OpenAi:ApiKey"] ?? throw new ArgumentNullException("Key cant be null",nameof(key));
                ResponsesClient aiClient = new ResponsesClient(key);
                builder.Services.AddSingleton(aiClient);
                //builder.Services.AddSingleton<Ai>();
                //builder.Services.AddSingleton<VocabServices>();
                builder.Services.AddScoped<Ai>();
                builder.Services.AddScoped<VocabServices>();
                builder.Services.AddScoped<SentenceServices>();
                builder.Services.AddScoped<DeskState>();

            }InitializeBuilderAi();

            //--- DB Services ---
            Directory.CreateDirectory("Data");
            var connectionString = builder.Configuration.GetConnectionString("Entries") ?? "Data Source=Data/Default.db";
            builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite(connectionString));


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if(!app.Environment.IsDevelopment()) {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();



            app.Run();
        }
    }
}
