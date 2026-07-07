# Deployment Runbook

## Pre-check

1. Build solution.
2. Run app locally.
3. Check `/api/live`.
4. Check `/api/ready`.

## Docker deployment

```bash
docker compose up --build
```

## CI/CD

Use:

```text
.github/workflows/ci.yml
.github/workflows/docker.yml
azure-pipelines.yml
```

## Azure deployment

Recommended production path:

1. Azure Container Registry
2. Azure Container Apps
3. Azure Key Vault
4. Application Insights
5. Managed Identity
6. Azure AI Search
7. Azure OpenAI
