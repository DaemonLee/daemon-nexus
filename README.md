# Daemon Nexus

**Daemon企业智能化管理平台** · **AI驱动的企业智能化经营管理平台**

**AI-Powered Enterprise Management Platform**

Daemon Nexus is a full-featured, modular enterprise management platform built with [ABP Framework](https://abp.io/) 10.7, .NET 10, Angular 22, and PostgreSQL. It is developed as an independent derivative of the MIT-licensed [MyERP](https://github.com/amerfathullah/MyERP) project, retaining the upstream ERP foundation while evolving toward AI Agent, MCP, RAG, intelligent business analysis, and enterprise collaboration capabilities.

- **Repository**: <https://github.com/DaemonLee/daemon-nexus> (private)
- **Original project**: [MyERP](https://github.com/amerfathullah/MyERP) — MIT License, Copyright (c) 2026 Amer Fathullah Nuaim Zakaria

[![CI](https://github.com/DaemonLee/daemon-nexus/actions/workflows/ci.yml/badge.svg)](https://github.com/DaemonLee/daemon-nexus/actions/workflows/ci.yml)

---

## Features

### Core ERP
- **Multi-company & Multi-branch** — full tenant isolation with per-company settings
- **Chart of Accounts** — hierarchical tree structure with 5 account types
- **Double-Entry Accounting** — enforced at domain level; every transaction produces balanced journal entries
- **Document Workflow** — configurable state machine: Draft → Submitted → Approved → Posted → Cancelled
- **Configurable Rules Engine** — tax rates, accounting rules, and contribution tables are data-driven (never hardcoded)

### Business Modules

| Module | Capabilities |
|--------|-------------|
| **Accounting** | General ledger, journal entries, journal entry templates, payment entries, payment requests, bank reconciliation, bank reconciliation statement, bank statement import, bank transaction rules, banks, bank accounts (types/subtypes/balances), budgets, period closing, month-end close, accounting periods, account categories, account closing balance, exchange rate revaluation, currency exchange, accounting dimensions, cost centers, cost center allocations, monthly distributions, fiscal years, finance books, payment orders, batch payments, invoice discounting, GL repost, repost accounting ledger, payment ledger repost, payment reconciliation, process payment reconciliation, unreconcile payments, process deferred accounting, ledger health monitor, outstanding invoices, party ledger, share management (shareholders, types, transfers), cashier closing, bank clearance, bank guarantees, cheque print templates, bisect statements, party links, cash flow forecast, opening balance, statement of accounts, Trial Balance / P&L / Balance Sheet / Cash Flow / Financial Ratios / Aging / Budget Variance reports, financial report templates, report templates |
| **Sales** | Quotations → Sales Orders → Delivery Notes → Sales Invoices, POS (opening/closing/profiles), blanket orders, pricing rules, promotional schemes, coupon codes, shipping rules, dunning (types), loyalty programs, subscriptions, installation notes, product bundles, packing slips, proforma invoices, shipments, sales partners (types), sales persons, territories, party-specific items, SO tracking board, pending delivery, quotation lost reasons, gross profit report |
| **Purchasing** | Material Requests → RFQ → Supplier Quotation comparison → Purchase Orders → Purchase Receipts → Purchase Invoices, subcontracting (orders, BOMs, inward), supplier scorecards, scorecard variables, supplier hold (block all/invoices/payments), incoterms, procurement dashboard, PO tracking board |
| **Inventory** | Items, item groups, brands, manufacturers, item attributes, item alternatives, item prices, item standard cost, item lead times, customs tariff numbers, warehouses (Standard/Transit/Rejected/SampleRetention types), bins, stock entries (14 purpose types), stock ledger (FIFO/Moving Average/LIFO), stock reconciliation (allow zero valuation rate), stock reservation, pick lists, putaway rules, landed costs, quality inspections (templates, parameter groups), quality actions, quality management (goals, reviews, procedures, meetings, feedback/feedback-templates, non-conformances), batch management, serial numbers, UOM categories, delivery trips, transit transfers, inventory aging report, stock reorder, repost item valuation, shipment parcel templates, secondary item valuation type, stock closing |
| **Tax** | Configurable tax categories & rules, item tax templates, tax charges templates, tax withholding categories/groups, lower deduction certificates, SST support, date-range effective rates, SST-02 filing, tax summary report |
| **HR & Payroll** | Employees, departments, designations, employee groups, leave management (types, allocation, balance), attendance, shift assignments/types, holiday lists, expense claims, loans, salary components, salary structures, salary slips, payroll entry (EPF/SOCSO/EIS/PCB), PDPA field-level security |
| **CRM** | Leads, opportunities, pipeline view, campaigns, email campaigns, contracts, contract templates, appointments (settings), prospects, competitors, market segments, industry types, sales stages, opportunity types/lost reasons, CRM settings |
| **Support** | Issues, issue types, issue priorities, service level agreements, support settings |
| **Projects** | Projects, project templates, project types, project updates, tasks, task types, activity types, activity costs, timesheets, timesheet billing |
| **Fixed Assets** | Asset categories, 3 depreciation methods (SL/DDB/WDV), asset repairs, capitalizations, asset movements, asset value adjustments, asset shift factors/allocations, asset maintenance logs/teams, locations, vehicles, drivers, driving license categories, sale/scrap lifecycle |
| **Manufacturing** | Bills of Material (explosion, phantom items, cycle detection), BOM creators, work orders, job cards, operations, routings, workstation types, workstations, production plans (MRP), master production schedules, production schedule, sales forecasts, material shortage summary, downtime entries, plant floors, manufacturing dashboard, manufacturing settings |
| **E-Invoice** | LHDN MyInvois integration (submit, validate, cancel), XAdES digital signing, dashboard, batch submit, submission logs, consolidation, reports, e-invoice settings |
| **Maintenance** | Maintenance schedules, maintenance visits, warranty claims |
| **Telephony** | Call logs, call types, telephony settings |
| **EDI** | Electronic data interchange code lists and common codes |

### Enterprise Features
- **Approval Workflows** — configurable multi-level approvals with amount thresholds and authorization rules
- **Cancel & Amend** — cancelled documents can be amended into a new version (e.g., `SI-001` → `SI-001-1`) linked via `AmendedFrom`; amendment index tracked
- **Automation Rules** — event-triggered actions (email, field updates, status changes)
- **Bulk Transactions** — background job queue for async batch operations (Queued/InProgress/Success/Failed/Retried)
- **Auto Repeat** — recurring document generation on schedule
- **Notifications** — in-app notification system with bell widget, email digest, email templates, notification logs
- **Import/Export** — CSV import (customers, items, suppliers) and export
- **POS** — Point of Sale interface with closing entries and consolidation
- **Audit Logging** — full audit trail on all entities (ABP built-in)
- **Health Checks** — `/health-status` endpoint with custom `AddDaemonNexusHealthChecks()` (DB, Redis)
- **Bank Statement Import** — automated bank transaction matching with configurable rules
- **Payment Reconciliation** — batch payment reconciliation with outstanding invoice matching
- **Statement of Accounts** — customer/supplier statement generation
- **Opening Balances** — streamlined opening balance entry for go-live
- **Document Series** — configurable naming series per document type
- **Print Formats** — customizable print templates with letter heads
- **Letter Heads** — company branding templates for printed documents
- **Terms & Conditions** — configurable terms templates per document type
- **Party Types** — configurable party classification (customer/supplier/employee/user)
- **Payment Terms Templates** — installment schedule templates
- **Settings** — granular module settings (accounts, buying, selling, stock, global, e-invoice)

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Runtime | .NET 10 (SDK 10.0.405+), C# 14 |
| Framework | ABP.IO 10.7 (DDD, multi-tenancy, permissions, audit) |
| Database | PostgreSQL 16 + Entity Framework Core |
| Cache | Redis 7 |
| Auth | OpenIddict (OAuth 2.0 / OIDC) |
| Frontend | Angular 22, NgRx SignalStore 22, Bootstrap 5 (LeptonX Lite) |
| Unit Tests | xUnit (backend), Vitest 5 (frontend) |
| E2E Tests | Playwright |
| Charts | Chart.js 4 |
| TypeScript | 5.9 |
| CI/CD | GitHub Actions |
| Deployment | Docker Compose + Traefik (TLS) |
| Container Registry | Docker Hub image names are placeholders (`daemonnexus/daemon-nexus-*`); no official images are published yet |

---

## Self-Hosted Deployment (Docker)

Deploy Daemon Nexus on any server with Docker. The repository is **private**, so clone it with an account that has access; unauthenticated `raw.githubusercontent.com` downloads will not work.

### Quick Start (Build Images Locally)

No official Daemon Nexus images are published to Docker Hub yet, so build the three images from the cloned repository first:

```bash
git clone https://github.com/DaemonLee/daemon-nexus.git
cd daemon-nexus

docker build -f src/DaemonNexus.HttpApi.Host/Dockerfile -t daemonnexus/daemon-nexus-api:latest .
docker build -f src/DaemonNexus.DbMigrator/Dockerfile -t daemonnexus/daemon-nexus-migrator:latest .
docker build -f angular/Dockerfile -t daemonnexus/daemon-nexus-web:latest ./angular

cd deploy
cp .env.example .env
docker compose up -d
```

Open http://localhost — login with `admin` / `1q2w3E*`

### Quick Install Script (Registry Images Required)

`deploy/install.sh` pulls images from the registry configured in `.env`, so it only works after you have built and pushed the three images to your own registry (or if you have mirrors available):

```bash
git clone https://github.com/DaemonLee/daemon-nexus.git
cd daemon-nexus
./deploy/install.sh
```

> **Image placeholders**: `daemonnexus/daemon-nexus-api`, `daemonnexus/daemon-nexus-migrator`, and `daemonnexus/daemon-nexus-web` are placeholder registry paths. No official images are published; replace the namespace with your own registry/account and push your builds there before using `docker compose pull`.

### What Gets Deployed

| Container | Image | Purpose |
|-----------|-------|---------|
| `daemon-nexus-db` | `postgres:16-alpine` | PostgreSQL database |
| `daemon-nexus-redis` | `redis:7-alpine` | Cache & distributed events |
| `daemon-nexus-migrator` | `daemonnexus/daemon-nexus-migrator` (placeholder) | Runs DB migrations & seeds admin user (exits after) |
| `daemon-nexus-api` | `daemonnexus/daemon-nexus-api` (placeholder) | .NET 10 REST API + OAuth server |
| `daemon-nexus-web` | `daemonnexus/daemon-nexus-web` (placeholder) | Angular frontend on Nginx |

> The PostgreSQL database name is `DaemonNexus` and the default database user is `daemonnexus`.

### Custom Configuration

```bash
# From the cloned private repository root
cd deploy
cp .env.example .env

# Edit settings (database password, URLs, ports)
nano .env

# Start
docker compose up -d
```

Key `.env` settings:

| Variable | Default | Description |
|----------|---------|-------------|
| `DB_PASSWORD` | `change_me_to_a_strong_password` | PostgreSQL password (**change this!**) |
| `DB_USER` | `daemonnexus` | PostgreSQL username |
| `DB_NAME` | `DaemonNexus` | Database name |
| `APP_URL` | `http://localhost:5000` | Public API URL (OAuth issuer & CORS) |
| `WEB_URL` | `http://localhost` | Public frontend URL |
| `HTTP_PORT` | `80` | Host port for the web frontend |
| `API_PORT` | `5000` | Host port for the API |
| `DAEMON_NEXUS_VERSION` | `latest` | Image tag — pin to a release (e.g. `1.0.0`) |
| `DAEMON_NEXUS_IMAGE_PREFIX` | `daemonnexus` | Registry namespace for your own images (placeholder; no official images) |
| `CERT_PASSPHRASE` | `change_me_to_a_strong_passphrase` | OAuth signing certificate passphrase |
| `REQUIRE_HTTPS` | `false` | Set `true` when behind a TLS reverse proxy |

### HTTPS (Custom Domain)

```bash
# From the repository root, use the local HTTPS overlay
cd deploy

# Set in .env:
# DOMAIN=daemon-nexus.yourdomain.com
# ACME_EMAIL=admin@yourdomain.com

docker compose -f docker-compose.yml -f docker-compose.https.yml up -d
```

Auto-provisions Let's Encrypt TLS certificates via Traefik.

### Update to Latest Version

> Requires the images to exist in the registry configured in `.env`. Daemon Nexus does not publish official images yet; rebuild and push your own images before pulling.

```bash
docker compose pull
docker compose up -d
```

### Backup

```bash
docker compose exec db pg_dump -U daemonnexus DaemonNexus | gzip > backup_$(date +%Y%m%d).sql.gz
```

See [deploy/README.md](deploy/README.md) for full self-hosting documentation (scaling, restore, troubleshooting).

---

## Development Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) **10.0.405 or later** — the repository's `global.json` sets 10.0.405 as the minimum SDK version with the `latestFeature` roll-forward policy and disables preview SDKs
- [Node.js 24](https://nodejs.org/)
- [pnpm](https://pnpm.io/) (`corepack enable && corepack prepare pnpm@11 --activate`)
- [Docker](https://www.docker.com/) (for PostgreSQL + Redis)

---

## Quick Start

### 1. Start Infrastructure

```bash
docker compose up -d postgres redis
```

### 2. Run Database Migrations

```bash
cd src/DaemonNexus.DbMigrator
dotnet run
```

### 3. Start the API

```bash
cd src/DaemonNexus.HttpApi.Host
dotnet run
```

### 4. Start the Angular App

```bash
cd angular
pnpm install
pnpm start
```

### Setup Script (PowerShell)

```powershell
./setup-dev.ps1
```

Runs DB migrations and generates Angular proxy services. Then manually start API and frontend per steps above.

### Developer Utilities

```bash
# Regenerate Angular API proxy services (after backend DTO changes)
cd angular && npx abp generate-proxy -t ng

# Symlink shared packages for local ABP package development
cd angular && pnpm symlinks:setup
cd angular && pnpm symlinks:remove

# Audit HttpClient usage (enforce proxy-service pattern)
cd angular/scripts && pwsh ./audit-httpclient-usage.ps1
```

---

## URLs

### Local Development (`dotnet run`)

| Service | URL |
|---------|-----|
| Angular App | http://localhost:4200 |
| API | https://localhost:44340 |
| Swagger UI | https://localhost:44340/swagger |

### Docker Full Stack (`docker compose up -d`)

| Service | URL |
|---------|-----|
| Angular App | http://localhost:4200 |
| API | http://localhost:5000 |
| Swagger UI | http://localhost:5000/swagger |

**Default Login:** `admin` / `1q2w3E*`

---

## Docker (Full Stack)

```bash
docker compose up -d
```

Starts PostgreSQL, Redis, API (`:5000`), and Angular (`:4200`).

---

## Project Structure

```
src/
├── DaemonNexus.Domain.Shared        → Constants, enums, error codes, localization
├── DaemonNexus.Domain               → Entities, domain services, repository interfaces, events
├── DaemonNexus.Application.Contracts → DTOs, application service interfaces, permissions
├── DaemonNexus.Application          → Application service implementations, Mapperly mapping profiles
├── DaemonNexus.EntityFrameworkCore  → DbContext, migrations (473), repository implementations
├── DaemonNexus.HttpApi              → API controllers
├── DaemonNexus.HttpApi.Host         → Host application (startup, middleware, configuration)
├── DaemonNexus.HttpApi.Client       → HTTP client proxies for service-to-service calls
└── DaemonNexus.DbMigrator           → Database migration console app

angular/                       → Angular 22 SPA (standalone components, NgRx SignalStore)
├── src/app/
│   ├── accounting/            → GL, Journal Entries/Templates, Payments, Payment Requests,
│   │                            Payment Orders, Bank Reconciliation, Bank Statement Import,
│   │                            Bank Transaction Rules, Banks, Bank Accounts, Cost Centers,
│   │                            Cost Center Allocations, Budgets, Period Closing, Month-End Close,
│   │                            Account Categories, Cheque Print Templates, Dimensions, Shares,
│   │                            Invoice Discounting, Party Ledger, Outstanding Invoices,
│   │                            Cash Flow Forecast, Ledger Health, Reports, Report Templates
│   ├── sales/                 → Quotations, Sales Orders, Delivery Notes, Invoices, POS
│   │                            (Opening/Closing/Profiles), Pricing Rules, Promotional Schemes,
│   │                            Coupon Codes, Blanket Orders, Dunnings (Types), Subscriptions,
│   │                            Proforma Invoices, Shipments, Sales Partners (Types), Sales Persons,
│   │                            Territories, Party-Specific Items, Pending Delivery,
│   │                            SO Tracking Board, Quotation Lost Reasons, Reports
│   ├── purchasing/            → Material Requests, RFQ, SQ Comparison, Purchase Orders,
│   │                            Receipts, Invoices, Subcontracting, Scorecards, Incoterms,
│   │                            Procurement Dashboard, PO Tracking Board, Reports
│   ├── inventory/             → Items, Item Groups, Brands, Manufacturers, Item Prices,
│   │                            Item Alternatives, Item Attributes, Item Lead Times, Item Standard
│   │                            Cost, Customs Tariff Numbers, Warehouses, Stock Entries, Stock
│   │                            Reconciliation, Stock Reservations, Pick Lists, Putaway Rules,
│   │                            Landed Costs, Quality Inspections (Templates, Parameter Groups),
│   │                            Quality Actions, Quality Management (Goals, Reviews, Procedures,
│   │                            Meetings, Feedback/Templates, Non-Conformances), Batches, Serials,
│   │                            Delivery Trips, Transit Transfers, Inventory Aging, Stock Reorder,
│   │                            Shipment Parcel Templates, Reports
│   ├── manufacturing/         → BOMs, BOM Creators, Work Orders, Job Cards, Operations, Routings,
│   │                            Workstations (Types), Production Plans, Master Production Schedules,
│   │                            Production Schedule, Sales Forecasts, Material Shortage Summary,
│   │                            Downtime Entries, Plant Floors, Manufacturing Dashboard, Reports
│   ├── e-invoice/             → LHDN Dashboard, Submission Logs, Reports, Consolidation, Store
│   ├── einvoice/              → E-Invoice batch submit, list, settings (standalone components)
│   ├── hr/                    → Employees, Departments, Designations, Employee Groups, Leave
│   │                            (Types/Allocation/Balance), Attendance, Shift Types/Assignments,
│   │                            Holiday Lists, Expense Claims, Loans, Salary Components,
│   │                            Salary Structures, Salary Slips, Payroll
│   ├── crm/                   → Leads, Opportunities, Pipeline, Campaigns, Email Campaigns,
│   │                            Contracts (Templates), Appointments (Settings), Prospects,
│   │                            Competitors, Market Segments, Industry Types, Sales Stages,
│   │                            Opportunity Types/Lost Reasons, CRM Settings
│   ├── support/               → Issues, Issue Types, Priorities, SLAs, Settings
│   ├── projects/              → Projects, Templates, Types, Updates, Tasks, Task Types,
│   │                            Activity Types/Costs, Timesheets, Timesheet Billing
│   ├── assets/                → Fixed Assets, Repairs, Capitalizations, Asset Movements,
│   │                            Value Adjustments, Shift Factors/Allocations, Maintenance
│   │                            Logs/Teams, Vehicles, Drivers, Locations
│   ├── tax/                   → Tax Categories, Item Tax Templates, Tax Charges Templates,
│   │                            Withholding Tax, Lower Deduction Certificates, SST-02 Filing
│   ├── workflow/              → Approval Rules, Approval Inbox, Pending Approvals
│   ├── automation/            → Automation Rules, Bulk Transactions, Auto Repeat
│   ├── maintenance/           → Maintenance Schedules, Visits, Warranty Claims
│   ├── communication/         → Communication Media
│   ├── telephony/             → Call Logs, Call Types, Settings
│   ├── edi/                   → EDI Code Lists, Common Codes
│   ├── utilities/             → Videos, Settings
│   ├── settings/              → Accounts/Buying/Selling/Stock/Global Settings, Company Settings,
│   │                            Customer Groups, Supplier Groups, Territories, Document Series,
│   │                            Authorization Rules, Letter Heads, Email Templates, Email Digest,
│   │                            Print Formats, Party Types, Payment Terms Templates,
│   │                            Terms & Conditions, E-Invoice Settings, Notification Logs
│   ├── import-export/         → CSV Import/Export
│   ├── companies/             → Company list, form, multi-company management
│   ├── customers/             → Customer list, form, detail, customer groups (tree)
│   ├── suppliers/             → Supplier list, form, detail, supplier groups (tree)
│   └── shared/                → Shared components, directives, pipes, guards, services, store
├── e2e/                       → Playwright E2E tests (auth setup, home, navigation, modules,
│                                sales-invoices, accounting+inventory) — Chromium + Firefox

test/
├── DaemonNexus.Domain.Tests         → 13,900+ unit tests (entities, domain services, business rules)
├── DaemonNexus.Application.Tests    → Integration tests (app services, conversion flows)
├── DaemonNexus.EntityFrameworkCore.Tests → Repository/query tests
├── DaemonNexus.TestBase             → Shared test fixtures and base classes
└── DaemonNexus.HttpApi.Client.ConsoleTestApp → HTTP client smoke tests

docs/
├── architecture.md            → System architecture & module map
├── deployment.md              → Full deployment guide (local, Docker, production)
├── testing.md                 → Testing strategy & coverage
├── api-reference.md           → REST API endpoint reference
└── malaysia-compliance.md     → LHDN, SST, EPF/SOCSO/EIS, PDPA compliance

etc/
├── abp-studio/                → ABP Studio run profiles
├── scripts/                   → Utility scripts
└── run-profiles/              → Launch profiles (initialize-solution.ps1, migrate-database.ps1)
```

---

## Running Tests

### Backend

```bash
dotnet test
```

Runs 13,900+ tests across all test projects (domain unit tests, application integration tests, EF repository tests).

### Frontend Unit Tests

```bash
cd angular && pnpm test          # one-shot
cd angular && pnpm test:watch    # interactive watch mode
```

### E2E Tests (Playwright)

Runs against Chromium and Firefox:

```bash
cd angular
npx playwright install --with-deps
pnpm test:e2e           # headless
pnpm test:e2e:ui        # interactive UI mode
```

---

## Deployment

### Production (Docker Compose + Traefik)

```bash
# Clone the private repository (authenticate first)
git clone https://github.com/DaemonLee/daemon-nexus.git
cd daemon-nexus/deploy

# Configure
cp .env.example .env
nano .env   # set DB_PASSWORD, CERT_PASSPHRASE, APP_URL, WEB_URL, etc.

# Deploy (includes PostgreSQL, Redis, migrator, API, web frontend)
docker compose up -d

# With HTTPS + Traefik (set DOMAIN and ACME_EMAIL in .env first)
docker compose -f docker-compose.yml -f docker-compose.https.yml up -d
```

> Images must be available in the registry configured in `.env`; no official images are published yet. See the build commands in the Self-Hosted Deployment section above.

> **Production stack** (`docker-compose.prod.yml` at repo root) also available — includes Traefik reverse proxy (`daemon-nexus-traefik`) with automatic TLS.

See [docs/deployment.md](docs/deployment.md) for full production setup guide.

### CI/CD

GitHub Actions workflows:
- **CI** (`ci.yml`): Runs on every push/PR to `main`/`develop`
  - **Backend**: restore, build (`-warnaserror`), test
  - **Frontend**: install, lint, type-check, unit tests, production build
  - **Docker Build** (on push to `main`): validates Dockerfile builds
- **Deploy** (`deploy.yml`): Triggered on `v*` tag push
  - Builds and pushes 3 images to Docker Hub when the required credentials/secrets are configured (`daemon-nexus-api`, `daemon-nexus-migrator`, `daemon-nexus-web`); no official images are published
  - Deploys to production via SSH (`/opt/daemon-nexus`) with `docker compose pull && up -d` (requires `production` environment approval and images pushed to the configured registry)

---

## Malaysia Compliance

| Feature | Status |
|---------|--------|
| LHDN e-Invoice (MyInvois) | ✅ Submit, validate, cancel, dashboard, reports |
| XAdES Digital Signing | ✅ RSA-SHA256, UBL Extension |
| SST Tax Engine | ✅ Configurable rates & rules, SST-02 filing |
| EPF Contribution | ✅ Data-driven (age/citizenship filters) |
| SOCSO Contribution | ✅ Data-driven (salary ceiling) |
| EIS Contribution | ✅ Data-driven |
| PCB/MTD | ✅ Graduated schedule (annual cumulative method) |
| PDPA Compliance | ✅ Field-level security, audit logging |
| Malaysian CoA Template | ✅ Seeded |

See [docs/malaysia-compliance.md](docs/malaysia-compliance.md) for details.

---

## Documentation

| Document | Description |
|----------|-------------|
| [Architecture](docs/architecture.md) | System architecture, layers, module map, data flows |
| [Deployment](docs/deployment.md) | Local, Docker, and production deployment guide |
| [Testing](docs/testing.md) | Test strategy, coverage, patterns |
| [API Reference](docs/api-reference.md) | REST endpoint documentation |
| [Malaysia Compliance](docs/malaysia-compliance.md) | LHDN, SST, payroll, PDPA |
| [Security](SECURITY.md) | Vulnerability reporting policy |

---

## Contributing

1. Create a feature branch from `main`
2. Follow ABP DDD conventions (see `.agents/AGENTS.md` and `.agents/skills/`)
3. Ensure all tests pass: `dotnet test`
4. Add tests for new domain logic
5. Update localization files (`en.json` + `ms-MY.json` at minimum; 21 locales supported)
6. Submit a PR to `main`

Use the [bug report](.github/ISSUE_TEMPLATE/bug_report.md) or [feature request](.github/ISSUE_TEMPLATE/feature_request.md) templates when opening issues.

---

## Upstream Attribution

Daemon Nexus is a derivative work based on the open-source **MyERP** project:

- **Upstream repository**: <https://github.com/amerfathullah/MyERP>
- **Upstream license**: MIT License
- **Copyright (c) 2026 Amer Fathullah Nuaim Zakaria**

The original Git commit history, authors, commit timestamps, `LICENSE`, copyright notices, and third-party license notices are preserved in this repository. Both the engineering layer (namespaces, projects, assemblies, solution metadata, and Angular workspace) and the runtime identifiers have been renamed to Daemon Nexus.

### Renamed Identifiers

- C# namespaces, project/assembly names, and file paths are now `DaemonNexus.*`
- Solution and ABP metadata are now `DaemonNexus.slnx`, `DaemonNexus.abpmdl`, `DaemonNexus.abpsln`
- Angular workspace/project name is `daemon-nexus`, with build output `dist/daemon-nexus`
- ABP permission identifiers (for example `DaemonNexus.Companies`)
- OAuth/OIDC client identifiers and scopes (`DaemonNexus_App`, `DaemonNexus_Swagger`, `DaemonNexus`)
- Database name (`DaemonNexus`), database user (`daemonnexus`), and EF Core migration history
- Domain error-code prefixes (`DaemonNexus:xxxxx`)
- Localization resource name (`DaemonNexus`) and localization key prefixes (`DaemonNexus::`)
- Setting definition prefix (`DaemonNexus`)

---

## Sponsorship

If the upstream MyERP project saves you time, consider supporting its original author:

- **GitHub Sponsors**: [@amerfathullah](https://github.com/sponsors/amerfathullah)
- **Patreon**: [patreon.com/amerfathullah](https://patreon.com/amerfathullah)
- **Ko-fi**: [ko-fi.com/amerfathullah](https://ko-fi.com/amerfathullah)

---

## License

Daemon Nexus is distributed under the [MIT License](LICENSE), retaining the original copyright notice. See [LICENSE](LICENSE) for details.
