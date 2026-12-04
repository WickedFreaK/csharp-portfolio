# VocabularyDesk

I built VocabularyDesk for a few people I know who are learning German. I wanted them to be
able to save a word the way they encountered it. If someone reads *fährt* in a sentence,
they can enter *fährt* and get an entry for *fahren*, with its English meaning, verb forms
and an example. The next time they practise, that entry is already in their collection.

Most of my earlier C# experience came from hobby projects in Unity. After working on
IssueDesk, I wanted to see how much of what I’d learned about .NET I could use in a second
project. VocabularyDesk is a C# web app built with .NET 10, ASP.NET Core and Blazor.

## What you can do

- Add German words and expressions individually or paste a whole list. Each learner has
  their own collection of words, sentences and learning progress.
- Search by German word. If there’s no direct match, the app also checks similar spellings
  and English meanings.
- Practise in either direction by hiding the German or English side. You can hold a button
  to reveal one answer, mark a word as known, or load just the words you still need to learn.
- Create sentence practice from your own vocabulary. The app prepares a prompt with your
  words and previous sentences for you to copy into a separate AI chat. When you paste the
  German sentences back into VocabularyDesk, the app uses the OpenAI API to translate them,
  add notes about the wording or grammar, and save them for review.

## How I built it

I wrote the main C# and Blazor logic for adding, displaying, searching and reviewing
entries. When a learner adds a word, my code sends the input to the API, reads the reply
into a C# object, checks whether the entry can be added, and saves it through Entity
Framework Core. Each learner’s collection lives in a separate SQLite database.

One bug came from checking for duplicates against the list on screen. If I searched for
one word and then added a different word I already had, the app could save it twice.
I changed the import to check the learner’s full collection. It now compares both the
dictionary form and the word type, and it remembers which entries it has already added
during the same import.

For longer word lists, I adapted the original single-word flow to run up to ten AI requests
at once. ChatGPT showed me how `Task.WhenAll` works. I used it in my import method, where
I still handle each result separately so the learner can see which words were added and
which ones need clarification.

That method is also a good example of how I write C#. I like being able to follow one
operation from the button click to the result. I keep related steps together, use early
returns for unusable input, and often return named values like `(Data, Error)` so I can see
at the call site what happened. You can follow the import in `RequestNewEntry()` in
[Desk.razor](VocabularyDesk/Components/Pages/Desk.razor).

## How I used AI during development

The vocabulary schema started with my idea of what would actually help someone learn a
word. For example, *die Bank* has two useful plurals. *Banken* refers to financial
institutions and *Bänke* to benches. I wanted an entry to be able to store both plurals
with a note explaining the difference. I brainstormed details like that with ChatGPT,
worked out the C# classes with its help, and **asked it to generate the vocabulary JSON
Schema from that design**. The schema tells the API which fields to return for each kind
of word. ChatGPT also helped me configure EF Core to store those forms with the entry.

I used ChatGPT to talk through ideas, explain unfamiliar parts of .NET, review code I’d
written and help diagnose bugs. I wrote the initial instructions for how the vocabulary
model should handle things like typos, reflexive verbs and ambiguous words, then used
ChatGPT to refine them. I also added a test mode that uses a second model to generate
inputs for the vocabulary model. One change came from reading those inputs. The tester
kept writing full requests for help, while a learner would usually just type a word.
I changed the instructions to ask for the kinds of inputs people actually use.

There were also pieces I asked ChatGPT to write directly. One was `Tokens.cs`, which
estimates the cost of each model response. When vocabulary answers still came back but
the usage logs stopped updating, I traced the failure to that helper. It expected details
about cached tokens that were missing from the response. Having the actual exception
gave me something specific to work through with ChatGPT. It also wrote the English and
Korean help page from my description of how learners should use the app.

I deployed VocabularyDesk on a Debian server so the learners could use it from their
phones and computers. ChatGPT guided me through the server setup and wrote the PowerShell
update script. My requirement was that an update had to preserve everyone’s saved work.
I ran the deployment, checked that the existing collections opened and new words saved,
then restored a backup and verified that all four SQLite files passed their integrity checks.