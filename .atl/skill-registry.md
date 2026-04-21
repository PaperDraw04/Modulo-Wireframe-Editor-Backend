# Skill Registry

**Delegator use only.** Any agent that launches sub-agents reads this registry to resolve compact rules, then injects them directly into sub-agent prompts. Sub-agents do NOT read this registry or individual SKILL.md files.

See `_shared/skill-resolver.md` for the full resolution protocol.

## User Skills

| Trigger | Skill | Path |
|---------|-------|------|
| Building .NET 8 backend services | dotnet-backend | C:/Users/lialis.LIALISBY/.config/opencode/skills/dotnet-backend/SKILL.md |
| .NET/C# code quality | dotnet-best-practices | C:/Users/lialis.LIALISBY/.config/opencode/skills/dotnet-best-practices/SKILL.md |
| Go testing patterns | go-testing | C:/Users/lialis.LIALISBY/.config/opencode/skills/go-testing/SKILL.md |
| React components | react-best-practices | C:/Users/lialis.LIALISBY/.agents/skills/react-best-practices/SKILL.md |
| Finding/installing skills | find-skills | C:/Users/lialis.LIALISBY/.agents/skills/find-skills/SKILL.md |
| Frontend UI/UX | frontend-ui-ux-engineer | C:/Users/lialis.LIALISBY/.agents/skills/frontend-ui-ux-engineer/SKILL.md |
| Creating AI skills | skill-creator | C:/Users/lialis.LIALISBY/.config/opencode/skills/skill-creator/SKILL.md |

## Compact Rules

Pre-digested rules per skill. Delegators copy matching blocks into sub-agent prompts as `## Project Standards (auto-resolved)`.

### dotnet-backend
- ASP.NET Core 8+ with Controller/Service/Repository layered architecture
- Use async/await always — never sync calls to I/O
- Repository pattern with interface — IEntityRepository<Entity>
- appsettings.json for config — no hardcoded strings in code
- Global exception handling via middleware
- JWT Bearer auth — validate ClaimsPrincipal
- Health checks endpoint at /healthz
- Use Result<T> pattern for service returns (Ok/Error)

### dotnet-best-practices
- Use C# 12 features: primary constructors, collection expressions, aliases
- All public APIs must have XML doc comments
- DI: constructor injection only, never ServiceLocator
- Logging: ILogger injection with category = typeof(T).FullName
- Nullability: enable nullable reference types
- Constants: PascalCase, static readonly for magic values
- Avoid IFormatProvider — inject ILocalizationService

## Project Conventions

| File | Path | Notes |
|------|------|-------|
| AGENTS.md | D:\Aplicacion tesis lia\Backend\AGENTS.md | Backend agent configuration |

Note: This is a NEW project — no existing code yet. Project conventions will be added as files are created.

### Relevant Conventions from AGENTS.md

- Controllers go in Controllers/ directory
- Services implement interfaces (IService pattern)
- Repositories handle MongoDB access
- Models for domain entities
- DTOs in DTOs/Requests and DTOs/Responses
- SignalR Hub in Hubs/
- XSD schema in Schemas/
- Naming: PascalCase for classes, camelCase for variables
- DTO suffix: Request/Response
- Error handling: specific domain exceptions, not generic