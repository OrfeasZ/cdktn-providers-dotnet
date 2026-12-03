using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.vpnGateway.VpnGatewayBgpSettingsInstance0BgpPeeringAddress")]
    public class VpnGatewayBgpSettingsInstance0BgpPeeringAddress : azurerm.VpnGateway.IVpnGatewayBgpSettingsInstance0BgpPeeringAddress
    {
        /// <summary>A list of custom BGP peering addresses to assign to this instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway#custom_ips VpnGateway#custom_ips}
        /// </remarks>
        [JsiiProperty(name: "customIps", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] CustomIps
        {
            get;
            set;
        }
    }
}
