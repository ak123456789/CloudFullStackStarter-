# Azure (primary): resource group that anchors the Azure-side modules
resource "azurerm_resource_group" "rg" {
  name     = "${var.project}-rg"
  location = var.location
}

# Plug portable modules in here (each internally targets a cloud):
# module "aks"      { source = "./modules/aks"      resource_group = azurerm_resource_group.rg.name }
# module "sql"      { source = "./modules/sql"      resource_group = azurerm_resource_group.rg.name }
# module "keyvault" { source = "./modules/keyvault" resource_group = azurerm_resource_group.rg.name }
#
# AWS (secondary) — e.g. EKS / RDS for workloads that live on AWS:
# module "eks" { source = "./modules/eks" region = var.aws_region }

output "azure_resource_group" {
  value = azurerm_resource_group.rg.name
}
