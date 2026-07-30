<p align="center">
  <img src="./assets/readme/hero.svg" width="100%" alt="PerfInsight — bilingual, dual-theme employee performance management platform for KPI tracking, competency assessment and evidence-based reviews">
</p>

<p align="center">
  <strong>Bilingual (Arabic / English · RTL) · Dual light/dark theme · Role-based dashboards · Real-time notifications</strong>
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white">
  <img alt="EF Core" src="https://img.shields.io/badge/EF_Core-9-512BD4?logo=dotnet&logoColor=white">
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL_Server-Express-CC2927?logo=microsoftsqlserver&logoColor=white">
  <img alt="SignalR" src="https://img.shields.io/badge/SignalR-real--time-512BD4">
  <img alt="Language" src="https://img.shields.io/badge/i18n-AR%20·%20EN%20(RTL)-818cf8">
  <img alt="Theme" src="https://img.shields.io/badge/theme-light%20·%20dark-0f1620">
</p>

---

PerfInsight is a web platform that helps organizations run **periodic employee performance evaluations** end-to-end: administrators and HR owners define evaluation periods, KPIs and competencies, employees self-assess and upload evidence, and department leads review and score — all from role-specific dashboards, in Arabic or English, with a light or dark interface.

> Demo numbers shown in the hero are illustrative. PerfInsight seeds a starter dataset on first run (see *Getting started*).

---

## ✨ What makes it different

- **Four role-based workspaces** — Admin, Organization, Department, and Employee areas, each with its own layout, sidebar and permissions.
- **Evidence-based scoring** — KPIs and competencies are weighted; employees attach evidence that reviewers verify before a score is locked.
- **Bilingual by design** — full Arabic (`ar`) and English (`en`) resource files with automatic RTL/LTR switching driven by `CultureInfo`.
- **Dual theme system** — a single CSS custom-property layer (`theme.css`) powers light and dark mode, toggled from any page and persisted to `localStorage`. Charts re-render on theme change.
- **Real-time** — a SignalR `NotificationHub` pushes unread counts and SweetAlert2 toasts to every role dashboard.
- **Auditable** — an `AuditLog` records administrative actions; status, priority, category and role lookups are centrally managed.

## 👥 Who uses it

| Area | Role | What they do |
| --- | --- | --- |
| **Admin** | Platform admin | Manage employees, departments, job titles, competencies & levels, categories, statuses, priorities, user roles; approve organizations; review requests; audit log |
| **Organization** | HR owner | Create evaluation periods, define KPIs (weight, priority, competency), review evidence, manage employees, view analytics |
| **Department** | Department lead | View department dashboard, manage employees, review performance reports |
| **Employee** | Employee | View personal dashboard, self-assess KPIs & competencies, upload evidence, track Skills |
| **Auth** | Everyone | Login, sign-up, pending-approval screen |

---

<p align="center">
  <img src="./assets/readme/workflow.svg" width="100%" alt="PerfInsight five-stage evaluation lifecycle: setup, define KPIs, self-assessment, evidence review, and score analytics">
</p>

## 🧭 Evaluation lifecycle

1. **Setup** — an organization signs up; an admin approves it and opens an evaluation period (deadline, category, total weight).
2. **Define KPIs** — the organization creates KPIs and links each to a competency, priority and weight, and competencies to competency levels.
3. **Self-assess** — employees rate themselves and upload supporting evidence against their assigned KPIs.
4. **Review** — the department / organization verifies the evidence and scores it.
5. **Analyze** — performance scores feed role dashboards and charts; SignalR notifies stakeholders in real time.

---

## 🛠 Tech stack

| Layer | Technology |
| --- | --- |
| Runtime | .NET 8, ASP.NET Core MVC |
| Data access | Entity Framework Core 9 · SQL Server · Repository pattern |
| Real-time | SignalR (`NotificationHub` at `/notificationHub`) |
| Auth | Cookie authentication · role-based authorization |
| Background / mail | SendGrid · SixLabors.ImageSharp (image handling) · SharpCompress |
| Localization | `SharedResource` `.resx` (en + ar) · culture-driven RTL/LTR |
| Frontend UI | Bootstrap 5.3 (RTL aware) · Bootstrap Icons · ApexCharts · DataTables · Select2 · SweetAlert2 · jQuery validation |
| Theming | CSS custom properties (`theme.css` + `components.css`) · `theme.js` toggle persisted to `localStorage` |
| Security | ASP.NET Core rate limiting |

---

## 🚀 Getting started

### Prerequisites
- **.NET 8 SDK**
- **SQL Server** (Express or higher) — the default connection uses `localhost` / `PerfInsightDb` with Windows auth. Adjust in `appsettings.json` if needed.

### Run

```bash
git clone <your-repo-url> PerfInsight
cd PerfInsight

# Restore + build
dotnet build PerfInsight.sln

# Run the web project (it is the startup project)
dotnet run --project PerfInsight/PerfInsight.csproj
```

On first launch the application calls `Database.EnsureCreated()` and seeds starter data (`DbSeeder.SeedAll`) — roles, lookup tables and demo accounts — so you can sign in immediately. No EF migrations are required.

### Configuration

Edit `PerfInsight/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=localhost;Initial Catalog=PerfInsightDb;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=True"
},
"SendGrid": {
  "ApiKey": "YOUR_SENDGRID_API_KEY",
  "FromEmail": "perfinsight.demo@gmail.com",
  "FromName": "PerfInsight"
}
```

Switch the interface language via the in-app language toggle (handled by the `Language` controller), and switch light/dark theme from the toggle in any layout's navbar / sidebar — the choice is remembered across visits.

---

## 📁 Project structure

```
PerfInsight/
├─ PerfInsight/                 # ASP.NET Core MVC web app
│  ├─ Areas/
│  │  ├─ Admin/                 # Platform administration
│  │  ├─ Auth/                  # Login · SignUp · Pending
│  │  ├─ Department/           # Department-lead workspace
│  │  ├─ Employee/             # Employee self-service workspace
│  │  └─ Organization/         # HR-owner workspace (periods, KPIs, review)
│  ├─ Hubs/                     # SignalR NotificationHub
│  ├─ Resources/                # SharedResource.en/ar (.resx)
│  └─ wwwroot/                  # CSS (theme · components · site · landing) · JS (theme · charts · app · landing)
├─ PerfInsight.Business/        # Domain services & view models
├─ PerfInsight.Data/            # EF Core context, models, enums, repository, DB seeder
└─ PerfInsight.Resources/       # Shared localization resources
```

## 📦 Key domain entities

`Organization · Employee · Department · JobTitle · Competency · CompetencyLevel · EmployeeCompetency · KPI · EmployeeKPI · EvaluationPeriod · EvaluationCategory · Evidence · PerformanceScore · Priority · Status · UserRole · PerfInsightUser · Notification · AuditLog`

---

## 🗺 Roadmap

- [ ] EF Core migrations instead of `EnsureCreated` for versioned schema evolution
- [ ] PDF export of performance reports
- [ ] 360° peer reviews
- [ ] Per-organization branding

## ⚠️ Notes

- Email sending requires a valid SendGrid API key; without it, sign-up verification mail will be skipped but the app still runs.
- The `/Admin` and area dashboards are role-gated — sign in with a seeded account of the matching role to see each workspace.

## 📄 License

Not yet specified. Add a `LICENSE` file if you intend to publish or accept contributions.

---

<!-- Optional attribution, removable: README built with the beautify-github-readme skill -->