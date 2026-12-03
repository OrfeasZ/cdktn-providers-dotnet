using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkManagerAdminRule
{
    [JsiiInterface(nativeType: typeof(INetworkManagerAdminRuleDestination), fullyQualifiedName: "azurerm.networkManagerAdminRule.NetworkManagerAdminRuleDestination")]
    public interface INetworkManagerAdminRuleDestination
    {
        /// <summary>The address prefix.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix NetworkManagerAdminRule#address_prefix}
        /// </remarks>
        [JsiiProperty(name: "addressPrefix", typeJson: "{\"primitive\":\"string\"}")]
        string AddressPrefix
        {
            get;
        }

        /// <summary>The address prefix type. For more information, see [this document](https://learn.microsoft.com/azure/virtual-network-manager/concept-security-admins#source-and-destination-types).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix_type NetworkManagerAdminRule#address_prefix_type}
        /// </remarks>
        [JsiiProperty(name: "addressPrefixType", typeJson: "{\"primitive\":\"string\"}")]
        string AddressPrefixType
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetworkManagerAdminRuleDestination), fullyQualifiedName: "azurerm.networkManagerAdminRule.NetworkManagerAdminRuleDestination")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetworkManagerAdminRule.INetworkManagerAdminRuleDestination
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The address prefix.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix NetworkManagerAdminRule#address_prefix}
            /// </remarks>
            [JsiiProperty(name: "addressPrefix", typeJson: "{\"primitive\":\"string\"}")]
            public string AddressPrefix
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The address prefix type. For more information, see [this document](https://learn.microsoft.com/azure/virtual-network-manager/concept-security-admins#source-and-destination-types).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix_type NetworkManagerAdminRule#address_prefix_type}
            /// </remarks>
            [JsiiProperty(name: "addressPrefixType", typeJson: "{\"primitive\":\"string\"}")]
            public string AddressPrefixType
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
