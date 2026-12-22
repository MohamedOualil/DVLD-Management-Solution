resource "random_string" "suffix" {
  length  = 8
  upper   = false
  special = false
}

resource "azurerm_storage_account" "terraform" {
  name                = "stdvldtf${random_string.suffix.result}"
  resource_group_name = azurerm_resource_group.foundation.name
  location            = var.storage_location

  account_tier             = "Standard"
  account_replication_type = "LRS"
  account_kind             = "StorageV2"

  min_tls_version                 = "TLS1_2"
  https_traffic_only_enabled      = true
  allow_nested_items_to_be_public = false
  shared_access_key_enabled       = false
  default_to_oauth_authentication = true

  blob_properties {
    versioning_enabled = true

    delete_retention_policy {
      days = 14
    }

    container_delete_retention_policy {
      days = 14
    }
  }

  tags = var.tags

  lifecycle {
    prevent_destroy = true
  }
}

resource "azurerm_storage_container" "terraform" {
  for_each = var.state_containers

  name                  = each.key
  storage_account_id    = azurerm_storage_account.terraform.id
  container_access_type = "private"

  lifecycle {
    prevent_destroy = true
  }
}
