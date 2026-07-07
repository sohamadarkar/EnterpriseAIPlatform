# Rollback Guide

## Docker rollback

Use the previous image tag:

```bash
docker run enterprise-ai-platform:<previous-tag>
```

## Kubernetes rollback

```bash
kubectl rollout undo deployment/enterprise-ai-platform -n enterprise-ai
```

## Azure Container Apps rollback

Use revision management in Azure Container Apps and route traffic back to the previous revision.
