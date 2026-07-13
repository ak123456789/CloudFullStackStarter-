terraform {
  required_version = ">= 1.9"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.0"
    }
  }
}

# Azure — primary control plane
provider "azurerm" {
  features {}
}

# AWS — secondary; hosts workloads that live here
provider "aws" {
  region = var.aws_region
}
