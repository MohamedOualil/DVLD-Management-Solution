variable "subscription_id" {
  description = "Azure subscription ID"
  type        = string
}

variable "project_name" {
  description = "Application name"
  type        = string
  default     = "dvld"
}

variable "location" {
  description = "Azure region for the foundation resource group"
  type        = string
  default     = "West Europe"
}

variable "storage_location" {
  description = "Azure region for the Terraform state storage account"
  type        = string
  default     = "France Central"
}

variable "tags" {
  description = "Foundation resource tags"
  type        = map(string)

  default = {
    Project     = "DVLD"
    ManagedBy   = "Terraform"
    Owner       = "Mohamed"
    Environment = "foundation"
  }
}

variable "state_containers" {
  description = "Private containers for separate Terraform states."
  type        = set(string)
  default     = ["bootstrap", "dev", "staging", "prod"]

  validation {
    condition     = alltrue([for name in ["bootstrap", "dev"] : contains(var.state_containers, name)])
    error_message = "The bootstrap and dev state containers are required."
  }
}

variable "state_admin_object_id" {
  description = "Entra object ID of the user migrating the bootstrap and dev states."
  type        = string
}
