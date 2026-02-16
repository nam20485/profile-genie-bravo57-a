# Profile Genie - Repository Summary

> **Quick Reference Guide** | Project Setup Complete | February 16, 2026

---

## 🎯 Project Identity

**Name:** Profile Genie  
**Purpose:** Automate the tedious process of applying for user research studies by intelligently learning and filling out repetitive screening surveys.

**Key Differentiator:** The innovative "Scout Agent" protocol uses a disposable secondary account to perform reconnaissance on multi-step questionnaires, then applies on behalf of the user with their primary account—combining stealth with efficiency.

---

## 📊 Repository State

**Status:** ✅ **Setup Complete - Ready for Development**

The project-setup workflow has been successfully completed. The repository now contains:
- Complete 7-project .NET Aspire solution
- Full planning documentation with 14 user stories
- Working build pipeline (0 errors, 0 warnings)
- Test framework ready for unit, integration, and E2E testing
- AI agent integrations configured (Claude, Gemini, OpenCode, Copilot)

---

## 🛠️ Technology Stack

| Category | Technology | Version |
|----------|------------|---------|
| **Runtime** | .NET | 9.0.100 |
| **Backend** | ASP.NET Core | 9.0.0 |
| **Frontend** | Blazor Server | 9.0.0 |
| **Orchestration** | .NET Aspire | 9.0.0 |
| **Database** | PostgreSQL | 16+ |
| **ORM** | Entity Framework Core | 9.0.0 |
| **Automation** | Microsoft Playwright | 1.49.0 |
| **Authentication** | ASP.NET Core Identity + JWT |
| **API Docs** | Swashbuckle (OpenAPI) | 7.0.0 |
| **Caching** | Redis | Latest |
| **Testing** | xUnit + Playwright Test | 2.9.2 |

---

## 🏗️ Architecture Overview

### Service-Oriented Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    .NET Aspire AppHost                      │
└──────────────┬──────────────────────────────────────────────┘
               │
       ┌───────┴───────┐
       │               │
┌──────▼──────┐ ┌──────▼──────┐
│ Blazor Web  │ │ Backend API │
│   (UI)      │ │  (API)      │
└──────┬──────┘ └──────┬──────┘
       │               │
       │        ┌──────▼──────────────┐
       │        │ Playwright Service  │
       │        │  (Automation)       │
       │        └──────┬──────────────┘
       │               │
       └───────┬───────┘
               │
       ┌───────▼───────────┐
       │  PostgreSQL       │
       │  (Database)       │
       └───────────────────┘
```

### Key Design Principles
- **Clean Architecture** - Clear separation of concerns
- **Repository Pattern** - Data access abstraction
- **DTO Contracts** - Shared data transfer objects
- **JWT Authentication** - Stateless, secure API access
- **Bot Evasion** - Human-like automation techniques

---

## 📁 Solution Structure

```
ProfileGenie.sln
├── ProfileGenie.AppHost/           # Aspire orchestration host
├── ProfileGenie.Web/               # Blazor Web UI
├── ProfileGenie.ApiService/        # ASP.NET Core REST API
├── ProfileGenie.PlaywrightService/ # Background automation worker
├── ProfileGenie.Data/              # EF Core data layer
├── ProfileGenie.Shared/            # Shared DTOs & contracts
└── ProfileGenie.Tests/             # xUnit test project
```

---

## 🚀 Quick Start

### Prerequisites
```bash
# Install .NET 9.0 SDK
# https://dotnet.microsoft.com/download/dotnet/9.0

# Install Playwright browsers
dotnet tool install --global Microsoft.Playwright.CLI
playwright install

# Install Aspire workload (optional)
dotnet workload install aspire
```

### Build & Test
```bash
# Build solution
dotnet build ProfileGenie.sln

# Run tests
dotnet test ProfileGenie.sln
```

### Run the Application

**Option 1: Individual Services**
```bash
dotnet run --project ProfileGenie.ApiService
dotnet run --project ProfileGenie.Web
dotnet run --project ProfileGenie.PlaywrightService
```

**Option 2: Via AppHost (requires Aspire workload)**
```bash
dotnet run --project ProfileGenie.AppHost
```

---

## 📋 Development Status

### ✅ Ready
- [x] Solution structure created
- [x] Entity Framework context scaffolded
- [x] Repository pattern implemented
- [x] DTOs and API contracts defined
- [x] Automation worker skeleton
- [x] Build pipeline verified
- [x] Test framework configured

### 🚧 Pending Implementation
**Phase 1: Core User & Profile Management (Priority: High)**
- PG-01: User Registration
- PG-02: User Login
- PG-03: User Logout
- PG-04: Manage Profile Data
- PG-05: Secure Credential Storage

**Phase 2: Automation Engine (Priority: High)**
- PG-06: Proof-of-Concept Scraping
- PG-07: Scout Agent Protocol
- PG-08: Unknown Question Review

**Phase 3: Application UX (Priority: Medium)**
- PG-09: Primary Account Workflow
- PG-10: Dashboard
- PG-11: Advanced Filtering

**Phase 4: Hardening (Priority: Medium-Low)**
- PG-12: Bot Evasion
- PG-13: CAPTCHA Handling
- PG-14: Interactive Fallback Mode (Stretch)

---

## 📚 Key Files

### Documentation
| File | Description |
|------|-------------|
| `PROJECT_SETUP_DEBRIEF.md` | Complete setup completion report |
| `plan_docs/Application Implementation Specification - Profile Genie.md` | Feature specification |
| `plan_docs/Architecture Document_ Profile Genie v1.md` | Technical architecture |
| `plan_docs/Detailed Development Plan_ Profile Genie v1.md` | User stories & acceptance criteria |
| `docs/TESTING.md` | Testing guidelines |

### Configuration
| File | Description |
|------|-------------|
| `ProfileGenie.sln` | Visual Studio solution |
| `global.json` | .NET SDK version |

### Project Entry Points
| Project | Entry File |
|---------|-----------|
| AppHost | `ProfileGenie.AppHost/Program.cs` |
| Web | `ProfileGenie.Web/Program.cs` |
| ApiService | `ProfileGenie.ApiService/Program.cs` |
| PlaywrightService | `ProfileGenie.PlaywrightService/Program.cs` |

---

## 🔗 Resources

- **Repository:** https://github.com/nam20485/ProfileGenie
- **Branch:** main
- **License:** See `LICENSE.md`

---

## 🎬 Next Step

Start with **PG-01: User Registration** - the foundation for all other features. Refer to the Detailed Development Plan for acceptance criteria.

---

*Generated as post-completion event for project-setup workflow*  
*Date: February 16, 2026*
