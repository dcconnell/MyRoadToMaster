# 🌊 MyRoadToMaster

> **myroadtomaster.com** — A career-progression blogging platform where professionals document their journey from Novice to Master in any tech field.

---

## Vision

MyRoadToMaster is an ocean of knowledge — a community-driven platform where tech professionals share their growth through rich markdown blog posts. Users progress through ranks (🐚 Novice → 🐟 Junior → 🐬 Mid → 🦈 Senior → 🐋 Master), with the exclusive Master rank earned through community peer review. The aquatic theme reflects the vast, deep ocean of knowledge the platform contains.

---

## Architecture

### Tech Stack

| Layer | Technology |
|---|---|
| **Orchestration** | .NET Aspire 13.x (AppHost + ServiceDefaults) |
| **Frontend/Backend** | .NET 10 Blazor Web App (Interactive Server Rendering) |
| **UI Framework** | MudBlazor 9.x (custom aquatic theme palette) |
| **Database** | PostgreSQL via `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` |
| **Auth** | ASP.NET Identity — **Passwordless email OTP** (no passwords) |
| **Markdown** | Markdig (server rendering) + Prism.js (syntax highlighting via JS interop) |
| **Image Storage** | Local disk initially → S3-compatible later (behind `IFileStorageService`) |
| **Email** | Gmail API via OAuth2 (behind `IEmailService` interface) |
| **Telemetry** | Aspire Dashboard — OpenTelemetry tracing, logs, metrics (zero config) |
| **Hosting** | Railway.com (`aspire publish --output-format docker-compose`) |
| **CI/CD** | GitHub Actions → `aspire publish` → Docker Compose → Railway |

### Authentication Flow (Passwordless OTP)

```
┌─────────────┐     ┌─────────────┐     ┌──────────────┐
│  Register   │     │   Login     │     │  Verify Code │
│             │     │             │     │              │
│ Username    │     │   Email     │───▶ │  6-digit OTP │────▶ Signed In
│ Email       │─────│             │     │  (10 min)    │      (home page)
│             │  │  │ Send Code → │     │              │
└─────────────┘  │  └─────────────┘     └──────────────┘
                 │                             │
        Create account                  Confirms email
        (email unconfirmed)             + signs user in
        Generate OTP ─────────────────▶
```

- **Register**: Username + email only. A random unusable password is generated internally. Account is created with `EmailConfirmed = false`. A 6-digit OTP is emailed. User enters code on verify page → email confirmed → signed in.
- **Login**: Enter email → system generates a 6-digit OTP → sent via Gmail API → user enters code on verify page → signed in.
- **Uniqueness**: Username and email must each be unique. If either is already taken, a vague error is shown (no info leakage).
- **No passwords to remember.** Ever.

### Solution Structure

```
MyRoadToMaster/
├── src/
│   ├── MyRoadToMaster.AppHost/                # .NET Aspire orchestrator
│   │   └── AppHost.cs                         # Wires PostgreSQL + Web project
│   ├── MyRoadToMaster.ServiceDefaults/        # Shared OTel, health checks, resilience
│   │   └── Extensions.cs
│   ├── MyRoadToMaster.Web/                    # Blazor Server app (UI layer)
│   │   ├── Components/
│   │   │   ├── Account/                       # Identity pages (Login, Register, VerifyCode)
│   │   │   │   ├── CustomUserClaimsPrincipalFactory.cs  # Adds UserRole claim for AppBar
│   │   │   │   └── Shared/AccountLayout.razor  # Ocean gradient auth layout
│   │   │   ├── Layout/                        # MainLayout with aquatic theme + role dropdown
│   │   │   └── Pages/                         # App pages (Home, Feed, Editor, etc.)
│   │   ├── wwwroot/
│   │   └── Program.cs
│   ├── MyRoadToMaster.Core/                   # Domain layer (MVC-style)
│   │   ├── Models/
│   │   │   ├── Entities/                      # ApplicationUser, BlogPost, Category, Tag, Follow, LoginCode, etc.
│   │   │   └── Enums/                         # UserRole, PostStatus, NotificationType, NominationStatus
│   │   ├── Interfaces/
│   │   │   ├── Repositories/                  # IRepository<T>, IBlogPostRepository, IUserRepository, etc.
│   │   │   └── Services/                      # IEmailService, IMarkdownService, IFileStorageService, ILoginCodeService
│   │   └── Exceptions/                        # DomainException, NotFoundException
│   ├── MyRoadToMaster.Infrastructure/         # Data & external services (MVC-style)
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Configurations/                # EF Fluent API (10+ entity configs)
│   │   │   ├── Repositories/                  # Repository<T>, BlogPostRepository, UserRepository, etc.
│   │   │   └── Migrations/
│   │   ├── Services/                          # GmailApiEmailService, MarkdownService, LoginCodeService, etc.
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs # DI registration for all infra services
│   └── MyRoadToMaster.Shared/                 # DTOs & cross-cutting (MVC-style)
│       ├── DTOs/                              # BlogPostDto, UserProfileDto, NominationDto, etc.
│       ├── Builders/                          # Fluent DTO builders (BlogPostDtoBuilder, etc.)
│       ├── Constants/                         # AppConstants (role thresholds, icons, pagination)
│       └── Helpers/                           # SlugHelper
├── tests/
│   ├── MyRoadToMaster.Tests.Unit/
│   └── MyRoadToMaster.Tests.Integration/
├── tools/
│   └── GetGmailRefreshToken/                  # One-time utility to obtain Gmail OAuth2 refresh token
└── .github/workflows/deploy.yml
```

### Key Patterns

- **Repository Pattern** — Generic `IRepository<T>` base + specialized interfaces per aggregate root (e.g., `IBlogPostRepository.GetFeedForUserAsync()`)
- **DTO Builders** — Fluent builder pattern: `new BlogPostDtoBuilder().WithTitle("...").WithAuthor(...).Build()`
- **MVC-style directories** — Core, Infrastructure, and Shared follow traditional .NET MVC folder conventions
- **Clean Architecture** — Core has zero dependencies. Infrastructure depends on Core. Web depends on all.

### Data Model

| Entity | Key Fields |
|---|---|
| **ApplicationUser** | DisplayName, Bio, AvatarUrl, Role (enum), PrimaryCategoryId, JoinedDate |
| **BlogPost** | Title, Slug, MarkdownContent, HtmlContent (pre-rendered), Status, AuthorId, CategoryId |
| **Category** | Name, Slug, Description (admin-managed: Software Eng, Data Science, DevOps, etc.) |
| **Tag** | Name, Slug (user-created freeform) |
| **PostTag** | PostId, TagId (M2M join) |
| **Follow** | FollowerId, FolloweeId |
| **LoginCode** | UserId, Code (6-digit), ExpiresAt, IsUsed |
| **MasterNomination** | NomineeId, NominatorId, CategoryId, Reason, Status, VoteCount |
| **MasterVote** | NominationId, VoterId (unique per nomination) |
| **Notification** | UserId, Type, Message, IsRead, RelatedEntityId |
| **PostImage** | PostId, Url, FileName, SizeBytes |

### User Roles

| Role      | Icon | How to Achieve |
|---        |---  |---                |
| Novice    | 🐚 | Default on signup |
| Junior    | 🐟 | Self-declared |
| Mid-Level | 🐬 | Self-declared |
| Senior    | 🦈 | Self-declared |
| Master    | 🐋 | **Community voted** — 10+ Senior votes required |

---

## Release Strategy

### Phase 0: Foundation ✅ (Complete)
> Aspire-orchestrated app with CI/CD, deployed to Railway.

- [x] .NET 10 Aspire solution with 8 projects
- [x] AppHost: PostgreSQL + Web orchestration
- [x] ServiceDefaults: OpenTelemetry, health checks, resilience
- [x] MudBlazor custom aquatic theme
- [x] Core: 11 entities, 4 enums, 8 repo interfaces, 4 service interfaces
- [x] Infrastructure: AppDbContext, 11 EF configurations, 8 repo implementations, 4 services
- [x] Shared: 6 DTOs, 4 fluent builders, constants, SlugHelper
- [x] EF Core migrations for PostgreSQL
- [x] **Passwordless auth**: Email OTP for both registration and login
- [x] Email verification on registration (OTP confirms email)
- [x] Username + email uniqueness enforcement (vague error messages for security)
- [x] Modern Login/Register/VerifyCode pages (pure HTML/CSS, SSR-compatible)
- [x] Gmail API email integration (OAuth2, `IEmailService` abstraction)
- [x] AppBar with role emoji (🐚🐟🐬🦈🐋) + username + CSS dropdown (Account / Sign Out)
- [x] Pure CSS user dropdown (no JS interop required — works on SSR pages)
- [x] AccountLayout: "🌊 MyRoadToMaster" links back to home
- [x] Health check uses HTTP endpoint (avoids dev SSL certificate issues)

### Phase 1: Core Blogging
> Users write, publish, and read markdown blog posts with syntax highlighting and images.

- [ ] User profile page (display name, bio, avatar upload, career field, role selection)
- [ ] Blog post editor (Markdig preview, Prism.js highlighting, image upload, category + tags, draft/publish)
- [ ] Post detail page at `/post/{slug}` (rendered HTML, author card with role badge)
- [ ] Homepage discovery feed (latest published, filterable by category/tag)
- [ ] User post listing (filterable by draft/published)
- [ ] Pagination on all list views

### Phase 2: Social Features
> Follow system, notifications, email alerts.

- [ ] Follow/Unfollow button, follower/following counts
- [ ] "Following" feed page
- [ ] Background notification service (`BackgroundService` + `Channel<T>`)
- [ ] MudBlazor notification bell + dropdown
- [ ] Email preference settings

### Phase 3: Roles & Peer Review
> Self-assigned Novice→Senior; Master via community vote.

- [ ] Self-assigned role selector on profile
- [ ] Aquatic role badges on user cards and posts
- [ ] Master nomination system (Senior+ nominates Senior, Senior+ votes)
- [ ] Nominations dashboard
- [ ] Admin panel for role overrides

### Phase 4: Polish & Launch
> Production-ready quality.

- [ ] SEO (meta, OG, sitemap, Article schema)
- [ ] Responsive design pass (mobile/tablet/desktop)
- [ ] Accessibility audit
- [ ] Rate limiting, XSS sanitization
- [ ] Landing page (ocean hero), error pages (aquatic 404/500)
- [ ] Aspire health checks for Railway, response caching, structured logging

### Future: Certifications
> Deferred — design post-launch.

- [ ] Certification tracks per category
- [ ] Quiz/assessment or project-based submissions
- [ ] Certificate PDF generation

---

## Development

### Prerequisites

- .NET 10 SDK
- Docker Desktop (for Aspire PostgreSQL container)
- Node.js (for future Prism.js assets)
- Google Cloud project with Gmail API enabled and an OAuth2 web client

### Gmail API Setup (One-Time)

The app sends OTP emails via the Gmail API using OAuth2. You need to set up credentials once.

#### 1. Create OAuth2 credentials in Google Cloud Console

1. Go to [Google Cloud Console](https://console.cloud.google.com/) → **APIs & Services** → **Credentials**
2. Create an **OAuth 2.0 Client ID** (type: Web application)
3. Add `http://localhost:8914/` to **Authorized redirect URIs**
4. Download the JSON client secret file
5. Enable the **Gmail API** under **APIs & Services** → **Library**

#### 2. Store client credentials in user secrets

```bash
cd src/MyRoadToMaster.Web
dotnet user-secrets set "Gmail:ClientId" "<your-client-id>"
dotnet user-secrets set "Gmail:ClientSecret" "<your-client-secret>"
```

#### 3. Obtain a refresh token

Run the included tool — it opens a browser for Google consent and prints the refresh token:

```bash
dotnet run --project tools/GetGmailRefreshToken
```

The tool will:
1. Prompt for your Client ID and Client Secret
2. Open your browser to Google's OAuth consent screen
3. Ask you to sign in with the Gmail account that will send emails (e.g., `info@myroadtomaster.com`)
4. Grant the "Send email on your behalf" permission
5. Print your refresh token to the terminal

Store the refresh token:

```bash
cd src/MyRoadToMaster.Web
dotnet user-secrets set "Gmail:RefreshToken" "<the-token-from-above>"
```

#### 4. When to re-run the tool

Re-run `GetGmailRefreshToken` if:
- The refresh token is revoked (e.g., you changed the Google account password)
- You see `Gmail API not configured` or `Failed to send email via Gmail API` in the logs
- You switch to a different sending email address
- The OAuth consent was set to "Testing" mode and the token expired after 7 days (move to "Production" to avoid this)

#### Configuration summary

| Key | Stored In | Description |
|---|---|---|
| `Gmail:ClientId` | User secrets | OAuth2 client ID from Google Cloud |
| `Gmail:ClientSecret` | User secrets | OAuth2 client secret |
| `Gmail:RefreshToken` | User secrets | Obtained via `GetGmailRefreshToken` tool |
| `Gmail:FromEmail` | `appsettings.json` | Sender address (e.g., `info@myroadtomaster.com`) |
| `Gmail:FromName` | `appsettings.json` | Sender display name (e.g., `MyRoadToMaster`) |

### Run Locally

```bash
# Start the full Aspire app (PostgreSQL + Web + Dashboard)
# Ensure docker desktop is currently running
dotnet run --project src/MyRoadToMaster.AppHost
```

The Aspire Dashboard will open automatically showing:
- **Web**: The Blazor app at `https://localhost:XXXX`
- **PostgreSQL**: Auto-provisioned container
- **Traces/Logs/Metrics**: Zero-config OpenTelemetry

### EF Core Migrations

```bash
dotnet ef migrations add <MigrationName> \
  --project src/MyRoadToMaster.Infrastructure \
  --startup-project src/MyRoadToMaster.Web \
  --output-dir Data/Migrations
```

Migrations are auto-applied on startup in Development mode.

### Build

```bash
dotnet build MyRoadToMaster.slnx
```

---

## Design Decisions

| Decision | Rationale |
|---|---|
| **Passwordless email OTP** | Modern UX, no passwords to remember. 6-digit code sent to email, expires in 10 min. Registration also requires OTP verification (email confirmation). |
| **Gmail API over SMTP** | Google Workspace accounts require OAuth2; basic SMTP auth doesn't work. Gmail API with refresh token is reliable and avoids app password workarounds. |
| **Pure HTML/CSS auth pages** | MudBlazor components (`MudTextField`, `MudMenu`) require JS interop and don't work on SSR/static pages. Blazor's `InputText` + custom CSS ensures form binding works with `[SupplyParameterFromForm]`. |
| **CSS dropdown (no JS)** | The user menu dropdown uses `:focus-within` CSS — works everywhere including SSR pages where MudBlazor's `MudMenu` would be inert. |
| **Role claim in principal** | `CustomUserClaimsPrincipalFactory` adds `UserRole` as a claim so the AppBar can show the correct emoji without querying the DB on every page load. |
| **.NET Aspire orchestration** | Auto-manages PostgreSQL container, free OTel dashboard, `aspire publish` for deployment |
| **Repository pattern** | Testable data access, clean separation, mockable interfaces |
| **DTO Builders (fluent)** | Clean entity→DTO mapping, readable construction in services |
| **MVC-style directories** | Core, Infrastructure, and Shared follow traditional .NET MVC folder conventions |
| **Markdig + Prism.js** | Server-side markdown→HTML + client syntax highlighting; proven combo |
| **Pre-rendered HTML stored** | Avoid re-rendering markdown on every page load |
| **Master = community-voted** | Senior+ nominate/vote, configurable threshold, admin override |
| **Mobile-first design** | All pages use responsive MudBlazor components, tested at 375px |

---

## License

See [LICENSE](LICENSE) for details.