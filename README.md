# Enterprise AI Platform v3.0 — Phase 3 Production Edition

This is a single integrated Phase 3 release.

## Included

- Clean Architecture solution
- API, Core, Infrastructure projects
- RBAC simulation
- Repository persistence
- JSON durable storage
- Azure OpenAI adapter with mock fallback
- Search/RAG provider abstraction
- Document upload portal
- Multi-agent orchestration
- Telemetry events
- Audit logs
- Human approval workflow
- Operations dashboard
- Docker assets
- GitHub Actions build workflow

## Run

```text
run-demo.bat
```

## Build

```text
build-check.bat
```

## Notes

This version is production-style but still portable. It does not require Azure, Docker, SQL Server, Node.js, or external NuGet packages to run locally.

For real production, connect:
- Microsoft Entra ID
- Azure SQL / SQL Server
- Azure OpenAI
- Azure AI Search
- Azure Key Vault
- Application Insights


## Phase 4 / v4.0 Update

Added:
- Executive Dashboard
- Premium UI theme
- Kiosk mode
- KPI cards
- Pipeline visualization
- Improved operations visuals
- Better demo-first UX

See `PHASE4_UI_GUIDE.md`.


## Phase 5 / v5.0 Update

Added:
- AI Feature Lab
- Prompt templates
- Prompt evaluation scoring
- Hallucination risk scoring
- Local agent memory
- AI capability inventory
- AI quality dashboard

See `PHASE5_AI_FEATURES_GUIDE.md`.


## Phase 6 / v6.0 Update

Added:
- Enterprise Security Center
- Security policy inventory
- Prompt injection scanner
- PII masking
- Secret detection
- Compliance controls
- Security dashboard

See `PHASE6_SECURITY_GUIDE.md`.


## Phase 7 / v7.0 Update

Added:
- DevOps and cloud deployment assets
- Docker and Docker Compose
- Kubernetes manifests
- Azure Container Apps Bicep
- Terraform starter
- GitHub Actions
- Azure DevOps pipeline
- Readiness/liveness endpoints
- Deployment and rollback runbooks

See `PHASE7_DEVOPS_CLOUD_GUIDE.md`.


## Phases 8, 9 and 10 Final Update

Added:
- Monitoring tab
- Portfolio tab
- Monitoring summary endpoint
- Trace stream endpoint
- Portfolio case-study endpoint
- Observability docs
- Final presentation runbook
- Training guide
- GitHub README template
- Resume bullets
- Case study
- Final release checklist

See `PHASE8_9_10_FINAL_RELEASE_GUIDE.md`.


## Demo Excellence Edition

Added:
- Auto Demo Mode
- Live animated request pipeline
- Agent console
- Live activity feed
- Better executive dashboard
- Improved demo-first experience

See `DEMO_EXCELLENCE_GUIDE.md`.


## CIBC-Inspired Interactive Guided Demo Update

Added:
- Presenter-led guided demo
- Step-by-step audience explanations
- Manual pacing controls
- CIBC-inspired red/gold theme
- Smoother transitions
- Consistent card/button typography
- Uploaded assets copied to `wwwroot/assets`

See `CIBC_INTERACTIVE_GUIDED_DEMO_GUIDE.md`.


## Simple Presenter Guided Demo Update

Added:
- Simplified presenter-first UI
- Highlighted Next button
- Step-by-step flow
- Related tab navigation after each action
- Less visual clutter for first-time users

See `SIMPLE_PRESENTER_GUIDE.md`.
