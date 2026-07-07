# Bicep Deployment

Deploy:

```bash
az group create -n rg-enterprise-ai -l canadacentral
az deployment group create -g rg-enterprise-ai -f infra/bicep/main.bicep -p containerImage=<your-acr-image>
```
