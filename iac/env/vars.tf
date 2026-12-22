variable "subscription_id" {
  description = "Azure subscription ID"
  type        = string
}

variable "project_name" {
  description = "Application name"
  type        = string
  default     = "dvld"
}

variable "env_id" {
  description = "Deployment environment"
  type        = string
  default     = "dev"

  validation {
    condition     = contains(["dev", "staging", "prod"], var.env_id)
    error_message = "Environment must be dev, staging or prod."
  }
}

variable "location" {
  description = "Azure region"
  type        = string
  default     = "West Europe"
}

variable "tags" {
  description = "Common Azure resource tags"
  type        = map(string)

  default = {
    Project   = "DVLD"
    ManagedBy = "Terraform"
    Owner     = "Mohamed"
  }
}