output "resource_group_name" {
  value = azurerm_resource_group.foundation.name
}

output "storage_account_name" {
  value = azurerm_storage_account.terraform.name
}

output "storage_account_id" {
  value = azurerm_storage_account.terraform.id
}

output "state_containers" {
  value = keys(azurerm_storage_container.terraform)
}
