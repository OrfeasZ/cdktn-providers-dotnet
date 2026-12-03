using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGateway
{
    [JsiiByValue(fqn: "azurerm.virtualNetworkGateway.VirtualNetworkGatewayBgpSettingsPeeringAddresses")]
    public class VirtualNetworkGatewayBgpSettingsPeeringAddresses : azurerm.VirtualNetworkGateway.IVirtualNetworkGatewayBgpSettingsPeeringAddresses
    {
        /// <summary>A list of Azure custom APIPA addresses assigned to the BGP peer of the Virtual Network Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#apipa_addresses VirtualNetworkGateway#apipa_addresses}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "apipaAddresses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApipaAddresses
        {
            get;
            set;
        }

        /// <summary>The name of the IP configuration of this Virtual Network Gateway.</summary>
        /// <remarks>
        /// In case there are multiple <c>ip_configuration</c> blocks defined, this property is <strong>required</strong> to specify.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#ip_configuration_name VirtualNetworkGateway#ip_configuration_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? IpConfigurationName
        {
            get;
            set;
        }
    }
}
