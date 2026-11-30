# MindCare Advanced — ASP.NET Core MVC + SQLite (.NET 10)

A responsive mental-wellbeing screening and support website built with C#, ASP.NET Core MVC, Entity Framework Core 10 and SQLite.

## Requirements
- .NET 10 SDK
- Visual Studio version supporting .NET 10, or Antigravity / another editor with the .NET 10 SDK
- Internet connection for Bootstrap, Chart.js and jsPDF CDNs

## Run
1. Extract the ZIP.
2. Open the folder containing `MindCare.csproj` in Antigravity.
3. Open a terminal in that folder.
4. Run:

```powershell
dotnet --version
dotnet restore
dotnet build
dotnet run
```

5. Open the exact HTTPS localhost URL printed by `dotnet run`.

## Features
- Registration, login, logout and secure password hashing
- Cookie authentication and Admin role authorization
- PHQ-9 depression symptom screening and GAD-7 anxiety symptom screening
- Adult confirmation, scoring bands and support guidance
- PHQ-9 item 9 follow-up safety messaging
- Consent-based personal score history (no individual answers stored)
- Personal history trend charts using Chart.js
- Downloadable client-generated PDF report using jsPDF
- Admin dashboard with aggregate-only activity charts
- Responsive Bootstrap UI for phones, tablets and desktops

## Create the first admin account
Set environment variables in the same PowerShell window before first run:

```powershell
$env:MINDCARE_ADMIN_EMAIL = "admin@example.com"
$env:MINDCARE_ADMIN_PASSWORD = "Use-A-Long-Unique-Password-Here"
dotnet run
```

On startup, the app creates that account as an administrator if it does not already exist, or promotes the matching existing account to admin. Registering a normal account never grants admin access. Sign in with the configured email/password; the Admin link appears in the navigation.

Use a strong, unique password. Do not commit real credentials to source control. For an already-seeded admin, the environment variables are not required on later starts.

## Main routes
- `/` — Home
- `/Account/Register` — Registration
- `/Account/Login` — Login
- `/Assessment` — Choose PHQ-9 or GAD-7
- `/Assessment/Start?instrument=PHQ-9` — PHQ-9
- `/Assessment/Start?instrument=GAD-7` — GAD-7
- `/History` — Private saved reports (login required)
- `/Admin` — Admin dashboard (Admin role required)
- `/Support` — Support and crisis information
- `/Home/Privacy` — Privacy information

## Screening tool notes
- PHQ-9 and GAD-7 are established adult self-report screening tools. The website does not diagnose depression or anxiety and does not replace clinical assessment.
- PHQ-9 scoring bands: 0–4 minimal, 5–9 mild, 10–14 moderate, 15–19 moderately severe, 20–27 severe.
- GAD-7 scoring bands: 0–4 minimal, 5–9 mild, 10–14 moderate, 15–21 severe.
- The PHQ-9 item 9 answer is used only to show an on-screen safety message; it is never stored in the database or PDF.
- The app requires users to confirm age 18+ because these are adult tools. Do not use adult screeners for minors.
- Screening scores are not diagnostic cut-offs for an individual and should be interpreted with context by a qualified professional.

## Privacy and data design
- Assessment answers are processed in memory only and are not persisted.
- If a signed-in user explicitly opts in, only instrument name, total score, severity band, date and account association are saved.
- Admin dashboard queries aggregate counts only; it does not expose user-level screening records.
- PDF generation happens in the browser; no answers are uploaded for PDF creation.
- This is an educational starter, not a production clinical service. Before deployment, conduct a privacy/security review, configure HTTPS and database permissions, implement retention and account-recovery policies, rate limiting, audit controls and a clinician-reviewed crisis workflow.

## Database upgrade warning
This starter uses `EnsureCreated` for simple database creation, not EF Core migrations. If you have an earlier MindCare `mindcare.db`, back it up first. For a local demo with no data to retain, stop the app and delete the old `mindcare.db`; the new schema will be created on next run. To preserve existing data, create and apply proper EF Core migrations instead.

## References
- PHQ-9: Kroenke K, Spitzer RL, Williams JBW. The PHQ-9: Validity of a brief depression severity measure. Journal of General Internal Medicine. 2001;16:606–613.
- GAD-7: Spitzer RL, Kroenke K, Williams JBW, Löwe B. A brief measure for assessing generalized anxiety disorder: the GAD-7. Archives of Internal Medicine. 2006;166:1092–1097.
- PHQ-9 is described as public domain by the American Psychological Association. GAD-7 is described as free to use by the American Thoracic Society resource page. Cite the original authors in derivative materials.

## CDN dependencies
The UI uses Bootstrap 5.3.3, Chart.js 4.4.7 and jsPDF 2.5.2 from public CDNs. For offline use or production, vendor and pin reviewed assets locally and apply an appropriate Content Security Policy.


## Assessment instruments
The assessment area includes three adult self-report tools:
- **PHQ-9** – depressive symptom screening.
- **GAD-7** – anxiety symptom screening.
- **WHO-5** – positive mental wellbeing over the previous two weeks. Each item is scored 0–5; the raw total is 0–25 and can be multiplied by four for a 0–100 wellbeing percentage. A raw score below 13 (below 50%) is commonly used as an indication for further assessment, not as a diagnosis.

WHO-5 source: World Health Organization, *The World Health Organization-Five Well-Being Index (WHO-5)* (2024): https://www.who.int/publications/m/item/who-ucn-msd-mhe-2024.01
The English item wording and scoring are also reproduced in the WHO document: https://cdn.who.int/media/docs/default-source/mental-health/who-5_english-original4da539d6ed4b49389e3afe47cda2326a.pdf

Scores from PHQ-9, GAD-7 and WHO-5 measure different constructs and must not be compared directly. These tools are screening aids only, not diagnostic or treatment tools. The website is a student project and not a substitute for clinical assessment.


## Complete wellness upgrade (added)
The complete upgrade adds:
- **Mood tracker:** one mood check-in per account per day, optional short note, recent history and delete action.
- **Personal journal:** create, edit, list and delete private account-owned entries. Journal text is stored in the local SQLite database; protect the database file and host device.
- **Personal dashboard:** overview of saved assessment summaries, monthly mood check-ins, journal count and recent activity.
- **Breathing exercises:** paced breathing timer with 4-4-4, 4-2-6 and 3-3-3 patterns. Stop if uncomfortable or dizzy.
- **Dark mode:** theme preference stored locally in the browser.
- **AI wellness companion:** optional server-side OpenAI Responses API integration. Chat is available only to signed-in users and only after explicit consent for each message. The website does not store chat messages and does not send journal entries, mood history or assessment records to the AI. The companion is not a therapist, doctor, diagnostic tool or emergency service.

### Configure the AI companion (optional)
An OpenAI API key is required for live AI replies. Create a key in your OpenAI Platform account, then set it in the same PowerShell window used to start the website:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
dotnet run
```

The key is read by the server from the environment and is never embedded in browser JavaScript or committed to the project. The default model is `gpt-6.2-sol`; change it with:

```powershell
$env:OpenAI__Model = "gpt-6.2-sol"
```

AI usage may incur API charges based on your provider account and model usage. Do not share your API key. The user sees an external-processing consent notice before sending a message. The app sends only the message text to the Responses API and requests `store: false`; provider-side handling is still subject to the provider's terms and data controls. Avoid entering identifying or highly sensitive information.

If no `OPENAI_API_KEY` is configured, the AI page explains how the site owner can enable it; the other features continue to work.

### Database upgrade and existing data
The app still uses `EnsureCreated` rather than EF Core migrations. To preserve the existing account and assessment tables, this version performs additive `CREATE TABLE IF NOT EXISTS` operations for the new mood and journal tables after startup. Existing MindCare users and screening history are retained. Back up `mindcare.db` before upgrading. Do not delete the database if you want to keep existing user accounts or reports.

### New routes
- `/Dashboard` — personal wellness dashboard (login required)
- `/Mood` — daily mood tracker (login required)
- `/Journal` — personal journal (login required)
- `/Breathing` — guided breathing timer
- `/WellnessAssistant` — optional AI companion (login required)

The AI integration uses the OpenAI **Responses API**. The Assistants API was sunset on August 26, 2026; new integrations should use Responses API. See the [OpenAI API quickstart](https://platform.openai.com/docs/quickstart) and [Assistants migration guide](https://platform.openai.com/docs/assistants/migration).

## Important deployment note
This is an educational student project, not a clinical product. Before real-world deployment, add a reviewed retention policy, backups, database encryption/permissions, account recovery, abuse prevention and rate limiting, security headers, logging controls, professional clinical review and a tested crisis escalation process. Journal notes are stored as ordinary text in SQLite in this starter. Do not use real patient records.
