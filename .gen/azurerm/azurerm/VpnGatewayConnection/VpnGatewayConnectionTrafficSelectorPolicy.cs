using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnGatewayConnection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.vpnGatewayConnection.VpnGatewayConnectionTrafficSelectorPolicy")]
    public class VpnGatewayConnectionTrafficSelectorPolicy : azurerm.VpnGatewayConnection.IVpnGatewayConnectionTrafficSelectorPolicy
    {
        /// <summary>A list of local address spaces in CIDR format for this VPN Gateway Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#local_address_ranges VpnGatewayConnection#local_address_ranges}
        /// </remarks>
        [JsiiProperty(name: "localAddressRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] LocalAddressRanges
        {
            get;
            set;
        }

        /// <summary>A list of remote address spaces in CIDR format for this VPN Gateway Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#remote_address_ranges VpnGatewayConnection#remote_address_ranges}
        /// </remarks>
        [JsiiProperty(name: "remoteAddressRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] RemoteAddressRanges
        {
            get;
            set;
        }
    }
}
