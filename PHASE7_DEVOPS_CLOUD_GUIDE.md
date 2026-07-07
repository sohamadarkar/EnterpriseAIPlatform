# Phase 7 — DevOps & Cloud Guide

This phase adds enterprise deployment and cloud-readiness assets.

## Added

- Production Dockerfile
- Docker Compose with volume
- Kubernetes manifests
- Azure Container Apps Bicep
- Terraform starter
- GitHub Actions CI workflow
- GitHub Actions Docker workflow
- Azure DevOps pipeline
- Production appsettings template
- Readiness and liveness endpoints
- Deployment runbook
- Rollback guide

## New endpoints

```text
GET /api/live
GET /api/ready
GET /api/version
```

## Local Docker

```bash
docker compose up --build
```

Open:

```text
http://localhost:5077
```

## Kubernetes

```bash
kubectl apply -f deploy/kubernetes/namespace.yaml
kubectl apply -f deploy/kubernetes/configmap.yaml
kubectl apply -f deploy/kubernetes/deployment.yaml
kubectl apply -f deploy/kubernetes/service.yaml
kubectl apply -f deploy/kubernetes/ingress.yaml
```

## Azure Container Apps

Use the Bicep template in:

```text
infra/bicep/main.bicep
```

## Terraform

Use the starter in:

```text
infra/terraform
```
