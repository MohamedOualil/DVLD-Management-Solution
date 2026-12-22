# Use a fixed identity so a different operator cannot silently change the grants.
resource "azurerm_role_assignment" "state_admin" {
  for_each = toset(["bootstrap", "dev"])

  scope                = "${azurerm_storage_account.terraform.id}/blobServices/default/containers/${azurerm_storage_container.terraform[each.key].name}"
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = var.state_admin_object_id
  principal_type       = "User"
}
