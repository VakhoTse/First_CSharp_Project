# IT Support System

A console application for an IT support company with three roles: **User**, **Admin**, and **Moderator**.
Users submit requests, Admins price them, Users accept quotes and leave feedback, and Moderators manage Admins and view AI analytics.

Built with C# on .NET 10, Entity Framework Core, and SQL Server.
The AI layer supports Google Gemini and OpenAI-compatible local servers (for example Ollama).

## Features

### Users
- Create an account and log in.
- Submit an IT support request; AI can suggest the service category and ask follow-up questions.
- View their own requests and statuses.
- Accept a priced quote.
- Rate the service (1–5) and leave a comment.

### Admins
- Apply to become an Admin through an AI-assisted interview, reviewed by a Moderator.
- View pending requests.
- Price a request and add technician notes.
- Use **Smart Briefing**: AI ranks pending requests by urgency, explains why, and suggests prices.

### Moderators
- Hire or remove Admins.
- Review Admin applications (rejected applications are kept for statistics).
- List all Admins.
- Configure AI providers and models (Gemini or local/OpenAI-compatible).
- Run **AI Report**: AI produces a markdown report from raw JSON data, including:
  - Admin login counts, accepted revenue, 40% admin benefit and 60% moderator share.
  - User login counts and total paid.
  - Total revenue, accepted/pending requests, and rejected admin applications.
  - Average rating and feedback summary.

### Other
- Passwords are hashed with **BCrypt**.
- Successful logins are counted per user and admin.
- Email notifications through Gmail SMTP (new requests, applications, quotes, approvals).
- Georgian and English interface.
- AI features use the active provider and model; data sent to the AI excludes passwords and emails.

## Requirements

- .NET 10 SDK
- SQL Server (local or Docker) with a database, e.g. `MyAspApp1`
- Optional: Google Gemini API key or a local OpenAI-compatible server such as Ollama
- Optional: Gmail account with an app password for email

## Setup

1. Clone the repository and open `Project_IT_STEP.sln` in Rider or Visual Studio.
2. Configure the database connection string in `Data/DataContext.cs` (`OnConfiguring`):

   ```csharp
   optionsBuilder.UseSqlServer(
       @"Server=localhost,1433;Database=MyAspApp1;User Id=sa;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True;");
   ```

3. Apply the migrations (from the project folder):

   ```bash
   dotnet ef database update
   ```

   In Rider/Visual Studio Package Manager Console you can also run:

   ```
   update-database
   ```

4. Create `bin/Debug/net10.0/Data/emailsettings.json` **after the first build**. The file must exist or the
   application throws while creating services on startup. If you do not want emails, use empty values:

   ```json
   {
     "Host": "smtp.gmail.com",
     "Port": 587,
     "SenderEmail": "your.address@gmail.com",
     "AppPassword": "your-16-character-app-password"
   }
   ```

5. Insert the first Moderator manually. Run this against your application database:

   ```sql
   USE MyAspApp1;

   INSERT INTO dbo.People (Name, LastName, Email, PasswordHash, LoginCount, Discriminator)
   VALUES (N'Main', N'Moderator', N'mod@it.com',
           N'$2b$12$DpGJG0PcZws/Ao0zY82Iqua5Qgij38iAjmWBTD8LRkdvIz9dQHUkS',
           0, N'Moderator');
   ```

   This account logs in as `mod@it.com` with password `Mod12345`.
   The hash is BCrypt and the discriminator must be exactly `Moderator`.

6. Run the project and choose the language at startup.

## Database

Main tables created by the migrations:

| Table | Purpose |
|---|---|
| `People` | Users, Admins, Moderators (TPH, separated by `Discriminator`) |
| `UserRequests` | Problem, category, status, price, admin who priced it, creation date |
| `AdminApplications` | Applications to become an Admin; rejected rows are retained |
| `AiProviders` | AI provider settings: type, URL, API key, model, active flag |
| `Feedbacks` | Rating and comment left by a user after accepting a quote |

## AI configuration

In the Moderator menu, open **AI Configuration**:

- **Gemini:** choose type `1`, URL `https://generativelanguage.googleapis.com`, and enter your API key.
- **Local / OpenAI-compatible:** choose type `2`, URL e.g. `http://localhost:11434`, answer `y` to local.
- Then choose a model and make the provider active.

The AI Report reads its instructions from `Skills/Summarize_Skill.md` and receives raw JSON data.
The report includes the 40% admin / 60% moderator revenue split.
For local models, prefer a fast text model (e.g. `gemma2-2b-local:latest`); slow thinking models may exceed the HTTP timeout.

## Project structure

```
Data/            DataContext and EF configuration
ENUM/            Enums (roles, statuses, categories, provider types)
Migrations/      EF Core migrations
Models/          Entity classes (Person, User, Admin, Moderator, UserRequest, Feedback, ...)
Interfaces/      Service interfaces
Services/        Business logic, storage, email, AI, reports
Menu/            Console menus for each role
Skills/          AI skill prompts (Summarize_Skill.md)
UI.cs            Console helpers and colors
Program.cs       Entry point and main menu
```

## Security notes

- Passwords are hashed with BCrypt (`BCrypt.Net-Next`), not stored in plain text.
- Do not commit real database passwords, SMTP app passwords, or AI API keys.
- Use `.gitignore` for `bin/`, `obj/`, `.idea/`, and local settings files.
- Email settings are loaded from `Data/emailsettings.json`; keep that file out of version control.
- AI analytics sends names, requests, prices, feedback, and application data to the configured provider.
  It does not send password hashes or emails. Use a local model if data should stay on the machine.

## Limitations

- Console application; single-user interaction per run.
- The connection string is configured in `Data/DataContext.cs`; moving it to environment variables/user secrets is recommended.
- `emailsettings.json` must exist at startup even when email is not used.
- AI analytics calculates numbers with an LLM from raw JSON. Keep datasets small; for large data use SQL aggregation.
- Language is selected per run and not saved.
