using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVault
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.keyVault.KeyVaultNetworkAcls")]
    public class KeyVaultNetworkAcls : azurerm.KeyVault.IKeyVaultNetworkAcls
    {
        /// <summary>Which traffic can bypass the network rules.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault#bypass KeyVault#bypass}
        /// </remarks>
        [JsiiProperty(name: "bypass", typeJson: "{\"primitive\":\"string\"}")]
        public string Bypass
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault#default_action KeyVault#default_action}.</summary>
        [JsiiProperty(name: "defaultAction", typeJson: "{\"primitive\":\"string\"}")]
        public string DefaultAction
        {
            get;
            set;
        }

        /// <summary>One or more IP Addresses, or CIDR Blocks which should be able to access the Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault#ip_rules KeyVault#ip_rules}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipRules", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IpRules
        {
            get;
            set;
        }

        /// <summary>One or more Subnet IDs which should be able to access this Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault#virtual_network_subnet_ids KeyVault#virtual_network_subnet_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "virtualNetworkSubnetIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? VirtualNetworkSubnetIds
        {
            get;
            set;
        }
    }
}
