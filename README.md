# Cloud Full-Stack Starter — AWS + Azure

Reference scaffold for a **hybrid-cloud** full-stack app:
**Angular** frontend · **C# / .NET 10** backend (Clean Architecture) · **Terraform** IaC across
**AWS + Azure** · **MikroTik → cloud IoT** hardware integration.

## Layout

```
backend/   .NET 10 solution: Api, Application, Domain, Infrastructure, DeviceGateway
frontend/  Angular SPA (standalone components + Signals, MSAL auth)
infra/     Terraform provisioning BOTH clouds (providers, root, modules/)
.github/   CI/CD pipeline (backend + frontend + terraform validate)
docs/       one-page architecture brief
```

## The portable core — why this survives on either cloud

| Concern | Portable choice | Beats |
|---|---|---|
| Infrastructure | **Terraform** | ARM / CloudFormation lock-in |
| Compute | **Kubernetes** (AKS / EKS) | App Service / Lambda only |
| Telemetry | **OpenTelemetry** | cloud-locked agents |
| Identity | **OIDC** (Entra ID federated with AWS IAM) | per-cloud silos |

Azure is the primary control plane (best .NET tooling + Entra ID); AWS hosts workloads that live there.

## Run locally

```
docker compose up                        # api + sql + redis
cd frontend && npm install && npm start  # Angular dev server
```

## Provision

```
cd infra && terraform init && terraform apply
```
