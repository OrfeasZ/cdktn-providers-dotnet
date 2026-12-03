using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnSite
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.vpnSite.VpnSiteLinkBgp")]
    public class VpnSiteLinkBgp : azurerm.VpnSite.IVpnSiteLinkBgp
    {
        /// <summary>The BGP speaker's ASN.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#asn VpnSite#asn}
        /// </remarks>
        [JsiiProperty(name: "asn", typeJson: "{\"primitive\":\"number\"}")]
        public double Asn
        {
            get;
            set;
        }

        /// <summary>The BGP peering IP address.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#peering_address VpnSite#peering_address}
        /// </remarks>
        [JsiiProperty(name: "peeringAddress", typeJson: "{\"primitive\":\"string\"}")]
        public string PeeringAddress
        {
            get;
            set;
        }
    }
}
