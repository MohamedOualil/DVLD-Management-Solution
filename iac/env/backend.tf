terraform {
  backend "azurerm" {
    storage_account_name = "stdvldtfof5hl9oq"
    container_name       = "dev"
    key                  = "dvld.tfstate"
    use_azuread_auth     = true
    use_cli              = true
  }
}