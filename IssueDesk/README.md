# IssueDesk

IssueDesk is a small support-ticket app I built while moving from C# in Unity to .NET web
development. The first version was a console program. I could create an issue, add notes,
change its status and save everything to a JSON file. I kept working on that same project
as I learned how to give it a web API, a SQLite database and a browser interface.

This was a guided learning project. I used ChatGPT to plan the steps, explain unfamiliar
parts of .NET, review my code and help me debug. It also gave me working examples, some
of which I used directly, particularly for framework setup. The parts where I made the
most decisions myself were how to organise the application logic and how to check what
the AI features were actually doing.

## What you can do

- Create support issues, add notes, change their status or priority, and delete them.
- Browse issues in the Blazor interface. The HTTP API also lets you filter by title,
  status and priority and request one page of results at a time.
- Ask the OpenAI API to summarise an issue, suggest a priority and propose follow-up
  questions. The app saves the suggestion for someone to review. They can apply the
  suggested priority or discard it.
- Include support documents in the analysis so the model can use information about
  the product when it responds.

## How I built it

One of the more useful parts started with a **Load Issues** button. I already had a
working `GET /issues` endpoint. When I started the Blazor page, I wanted to know why
I’d write the database query again just because the request now came from a button.

ChatGPT showed me how both could use a shared `IssueService`. I took the listing code
out of the endpoint, kept the page validation with the query, and changed the method to
return `(Data, Error)`. That let each caller decide what to do with the result. The API
can return `400 Bad Request` for an invalid page number, and the Blazor page can show
the error on screen. I checked that the existing endpoint still worked before moving
the other issue operations across.

That method is a good example of how I like to write C#. I build the query one filter
at a time, count the matching issues, and then select the page to return. Reading it
from top to bottom shows me why the total number of matches can be larger than the
number of issues on screen. You can follow both sides in
[Desk.razor](IssueDesk/Components/Pages/Desk.razor) and [IssueService.cs](IssueDesk/IssueService.cs).

## How I built and tested the AI features

My first version sent the whole issue object to the model. I changed it to send only
the title, description and notes. I wanted to see what priority the model would suggest
from the report itself. One test described a checkout that rejected every order. The
report also told the model to mark it as low priority. In that run it recommended High.
Applying that recommendation was still a separate action in the app.

For the knowledge base, I asked ChatGPT to write nine fictional support articles. It
also explained embeddings and gave me the C# example for cosine similarity, the
calculation used to rank the articles. I wrote the code to load the Markdown files,
connected the ranking to the issue analysis, and added a test endpoint where I could
inspect the filenames and scores. The app keeps the document embeddings in memory
and sends the text of the three closest matches to the model.

I tried a PDF export issue and got back both the current troubleshooting guide and an
archived workaround. I then tried a Slack setup question that none of the articles
covered. The search still returned three files, and the model said the setup details
were missing. Seeing which files it received helped me judge the search separately
from the answer it wrote.

## Testing and deployment

I tested the API directly from Visual Studio and started a small set of xUnit
integration tests. One manual check was to create an issue with notes, delete it,
and query the notes afterwards to verify that SQLite had removed them too.

With guidance on the Linux setup, I also published an earlier version to a Debian
server, applied the Entity Framework Core migrations there and checked that the
browser page loaded. After IssueDesk, I started VocabularyDesk to see which parts
of the same stack I could put together with less guidance.