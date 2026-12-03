using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnSite
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.vpnSite.VpnSiteLink")]
    public class VpnSiteLink : azurerm.VpnSite.IVpnSiteLink
    {
        /// <summary>The name which should be used for this VPN Site Link.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#name VpnSite#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>bgp block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#bgp VpnSite#bgp}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "bgp", typeJson: "{\"fqn\":\"azurerm.vpnSite.VpnSiteLinkBgp\"}", isOptional: true)]
        public azurerm.VpnSite.IVpnSiteLinkBgp? Bgp
        {
            get;
            set;
        }

        /// <summary>The FQDN of this VPN Site Link.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#fqdn VpnSite#fqdn}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fqdn", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Fqdn
        {
            get;
            set;
        }

        /// <summary>The IP address of this VPN Site Link.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#ip_address VpnSite#ip_address}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? IpAddress
        {
            get;
            set;
        }

        /// <summary>The name of the physical link at the VPN Site. Example: `ATT`, `Verizon`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#provider_name VpnSite#provider_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "providerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ProviderName
        {
            get;
            set;
        }

        /// <summary>The speed of the VPN device at the branch location in unit of mbps.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_site#speed_in_mbps VpnSite#speed_in_mbps}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "speedInMbps", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SpeedInMbps
        {
            get;
            set;
        }
    }
}
