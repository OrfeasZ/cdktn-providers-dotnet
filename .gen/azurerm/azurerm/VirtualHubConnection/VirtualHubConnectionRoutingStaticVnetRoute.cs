using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubConnection
{
    [JsiiByValue(fqn: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingStaticVnetRoute")]
    public class VirtualHubConnectionRoutingStaticVnetRoute : azurerm.VirtualHubConnection.IVirtualHubConnectionRoutingStaticVnetRoute
    {
        /// <summary>A list of CIDR Ranges which should be used as Address Prefixes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#address_prefixes VirtualHubConnection#address_prefixes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "addressPrefixes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? AddressPrefixes
        {
            get;
            set;
        }

        /// <summary>The name which should be used for this Static Route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#name VirtualHubConnection#name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Name
        {
            get;
            set;
        }

        /// <summary>The IP Address which should be used for the Next Hop.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#next_hop_ip_address VirtualHubConnection#next_hop_ip_address}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "nextHopIpAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NextHopIpAddress
        {
            get;
            set;
        }
    }
}
