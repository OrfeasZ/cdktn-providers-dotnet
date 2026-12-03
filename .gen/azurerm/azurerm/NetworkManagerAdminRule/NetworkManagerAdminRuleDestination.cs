using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkManagerAdminRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.networkManagerAdminRule.NetworkManagerAdminRuleDestination")]
    public class NetworkManagerAdminRuleDestination : azurerm.NetworkManagerAdminRule.INetworkManagerAdminRuleDestination
    {
        /// <summary>The address prefix.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix NetworkManagerAdminRule#address_prefix}
        /// </remarks>
        [JsiiProperty(name: "addressPrefix", typeJson: "{\"primitive\":\"string\"}")]
        public string AddressPrefix
        {
            get;
            set;
        }

        /// <summary>The address prefix type. For more information, see [this document](https://learn.microsoft.com/azure/virtual-network-manager/concept-security-admins#source-and-destination-types).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_manager_admin_rule#address_prefix_type NetworkManagerAdminRule#address_prefix_type}
        /// </remarks>
        [JsiiProperty(name: "addressPrefixType", typeJson: "{\"primitive\":\"string\"}")]
        public string AddressPrefixType
        {
            get;
            set;
        }
    }
}
