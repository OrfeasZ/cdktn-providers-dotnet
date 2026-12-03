using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DatabricksWorkspace
{
    [JsiiByValue(fqn: "azurerm.databricksWorkspace.DatabricksWorkspaceCustomParameters")]
    public class DatabricksWorkspaceCustomParameters : azurerm.DatabricksWorkspace.IDatabricksWorkspaceCustomParameters
    {
        /// <summary>The ID of an Azure Machine Learning Workspace to link with Databricks Workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#machine_learning_workspace_id DatabricksWorkspace#machine_learning_workspace_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "machineLearningWorkspaceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MachineLearningWorkspaceId
        {
            get;
            set;
        }

        /// <summary>Name of the NAT gateway for Secure Cluster Connectivity (No Public IP) workspace subnets (only for workspace with managed Virtual Network).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#nat_gateway_name DatabricksWorkspace#nat_gateway_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "natGatewayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NatGatewayName
        {
            get;
            set;
        }

        private object? _noPublicIp;

        /// <summary>Whether public IP Addresses are not allowed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#no_public_ip DatabricksWorkspace#no_public_ip}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "noPublicIp", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? NoPublicIp
        {
            get => _noPublicIp;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _noPublicIp = value;
            }
        }

        /// <summary>The name of the Private Subnet within the Virtual Network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#private_subnet_name DatabricksWorkspace#private_subnet_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateSubnetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateSubnetName
        {
            get;
            set;
        }

        /// <summary>The resource ID of the `azurerm_subnet_network_security_group_association` resource which is referred to by the `private_subnet_name` field.</summary>
        /// <remarks>
        /// This is the same as the ID of the subnet referred to by the <c>private_subnet_name</c> field.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#private_subnet_network_security_group_association_id DatabricksWorkspace#private_subnet_network_security_group_association_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateSubnetNetworkSecurityGroupAssociationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateSubnetNetworkSecurityGroupAssociationId
        {
            get;
            set;
        }

        /// <summary>Name of the Public IP for No Public IP workspace with managed Virtual Network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#public_ip_name DatabricksWorkspace#public_ip_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "publicIpName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PublicIpName
        {
            get;
            set;
        }

        /// <summary>The name of the Public Subnet within the Virtual Network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#public_subnet_name DatabricksWorkspace#public_subnet_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "publicSubnetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PublicSubnetName
        {
            get;
            set;
        }

        /// <summary>The resource ID of the `azurerm_subnet_network_security_group_association` resource which is referred to by the `public_subnet_name` field.</summary>
        /// <remarks>
        /// This is the same as the ID of the subnet referred to by the <c>public_subnet_name</c> field.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#public_subnet_network_security_group_association_id DatabricksWorkspace#public_subnet_network_security_group_association_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "publicSubnetNetworkSecurityGroupAssociationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PublicSubnetNetworkSecurityGroupAssociationId
        {
            get;
            set;
        }

        /// <summary>Default Databricks File Storage Account name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#storage_account_name DatabricksWorkspace#storage_account_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountName
        {
            get;
            set;
        }

        /// <summary>Storage Account SKU name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#storage_account_sku_name DatabricksWorkspace#storage_account_sku_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountSkuName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountSkuName
        {
            get;
            set;
        }

        /// <summary>The ID of a Virtual Network where this Databricks Cluster should be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#virtual_network_id DatabricksWorkspace#virtual_network_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "virtualNetworkId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? VirtualNetworkId
        {
            get;
            set;
        }

        /// <summary>Address prefix for Managed Virtual Network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/databricks_workspace#vnet_address_prefix DatabricksWorkspace#vnet_address_prefix}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "vnetAddressPrefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? VnetAddressPrefix
        {
            get;
            set;
        }
    }
}
