using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageAccount.StorageAccountNetworkRules")]
    public class StorageAccountNetworkRules : azurerm.StorageAccount.IStorageAccountNetworkRules
    {
        /// <summary>The default action of allow or deny when no other rules match.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#default_action StorageAccount#default_action}
        /// </remarks>
        [JsiiProperty(name: "defaultAction", typeJson: "{\"primitive\":\"string\"}")]
        public string DefaultAction
        {
            get;
            set;
        }

        /// <summary>Whether traffic is bypassed for Logging/Metrics/AzureServices.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#bypass StorageAccount#bypass}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "bypass", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Bypass
        {
            get;
            set;
        }

        /// <summary>List of public IP or IP ranges in CIDR Format.</summary>
        /// <remarks>
        /// Only IPv4 addresses are allowed. /31 CIDRs, /32 CIDRs, and Private IP address ranges (as defined in <a href="https://tools.ietf.org/html/rfc1918#section-3">RFC 1918</a>), are not allowed.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#ip_rules StorageAccount#ip_rules}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipRules", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IpRules
        {
            get;
            set;
        }

        private object? _privateLinkAccess;

        /// <summary>private_link_access block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#private_link_access StorageAccount#private_link_access}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.StorageAccount.IStorageAccountNetworkRulesPrivateLinkAccess" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateLinkAccess", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.storageAccount.StorageAccountNetworkRulesPrivateLinkAccess\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? PrivateLinkAccess
        {
            get => _privateLinkAccess;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.StorageAccount.IStorageAccountNetworkRulesPrivateLinkAccess[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.StorageAccount.IStorageAccountNetworkRulesPrivateLinkAccess).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _privateLinkAccess = value;
            }
        }

        /// <summary>A list of resource IDs for subnets.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#virtual_network_subnet_ids StorageAccount#virtual_network_subnet_ids}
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
