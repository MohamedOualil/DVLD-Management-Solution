locals {
  name_prefix = "${var.project_name}-${var.env_id}"

  resource_group_name = "rg-${local.name_prefix}"

  common_tags = merge(var.tags, {
    Environment = var.env_id
  })
}