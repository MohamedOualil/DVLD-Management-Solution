resource "azurerm_resource_group" "foundation" {
  name     = "rg-${var.project_name}-foundation"
  location = var.location
  tags     = var.tags

  lifecycle {
    prevent_destroy = true
  }
}
