# InfoTrack – Solicitor Finder

**Please use angular 10. It will not build on the latest version of angular. Used SQLite as did not have the SQLExpress and local DB setup. Also used ADO.Net as this is what I have most experience with. Normally, I use stored procedures with full version of sql server but used embeded sql queris for this as was using sqLite.**

**Known bugs:
Address is not being returned by the scraper. Need to debug further to see what is causing this.**


A .NET 10 Web API + Angular 10 SPA that scrapes conveyancing solicitor data from [solicitors.com](https://www.solicitors.com) by location.

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 10.0+ |
| Node.js | 12+ |
| npm | 6+ |
| Angular CLI | `npm install -g @angular/cli@10` |

No database installation required — SQLite is bundled with the application.

---

## Running the backend

```bash
cd backend/InfoTrack.SolicitorScraper.API
dotnet restore
dotnet run
```

The API starts on **http://localhost:5000**.  
API docs (Scalar UI): http://localhost:5000/scalar/v1

**Database:** SQLite (`solicitors.db` created automatically in the project folder on first run).

**Connection string** is in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=solicitors.db"
}
```

---

## Running the frontend

```bash
cd frontend/infotrack-client
npm install
ng serve
```

> Built for **Angular 10**. Uses NgModule (not standalone components) and `*ngFor`/`*ngIf` directives.

Open **http://localhost:4200**.

The Angular app calls the API at `http://localhost:5000/api` (configured in `src/environments/environment.ts`).

---

## Features

- **Custom HTML scraper** – no third-party HTML parsing libraries; uses `System.Text.RegularExpressions` against real server-rendered HTML
- **Adjustable location list** – add/remove cities from the UI before each scrape
- **New solicitor detection** – alerts when firm names appear for the first time compared to previous runs
- **Report view** – solicitors grouped by location with contact details
- **History** – all past scrape sessions saved to DB, viewable any time
- **CORS** pre-configured for `localhost:4200`

---

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/solicitors/search` | Run scrape for given locations |
| `GET`  | `/api/solicitors/locations` | Get default location list |
| `GET`  | `/api/solicitors/history` | All past searches (summary) |
| `GET`  | `/api/solicitors/history/{id}` | Full results for a past search |

**Search request body:**
```json
{ "locations": ["London", "Manchester"] }
```

---

## Project structure

```
InfoTrackSolicitors/
├── backend/InfoTrack.SolicitorScraper.API/
│   ├── Controllers/SolicitorsController.cs   # REST API
│   ├── Data/
│   │   ├── IDbConnectionFactory.cs           # ADO.NET connection factory interface
│   │   ├── SqliteConnectionFactory.cs        # SqliteConnection factory implementation
│   │   ├── ISolicitorRepository.cs           # Repository interface
│   │   ├── SolicitorRepository.cs            # ADO.NET implementation (inline SQL)
│   │   └── DbInitializer.cs                  # Creates tables on startup if they don't exist
│   ├── Models/                               # Entities + DTOs
│   └── Services/
│       ├── HtmlParser.cs                     # Custom HTML scraper (no 3rd-party libs)
│       └── SolicitorScraperService.cs        # Orchestration + DB persistence
├── frontend/infotrack-client/
│   └── src/app/
│       ├── components/search-panel/          # Location manager + trigger
│       ├── components/results-grid/          # Report + Insights + Raw data tabs
│       ├── components/history/               # Past search browser
│       ├── models/solicitor.model.ts
│       └── services/solicitor.service.ts
└── database.sql                              # SQLite schema (reference only — auto-created on run)
```
