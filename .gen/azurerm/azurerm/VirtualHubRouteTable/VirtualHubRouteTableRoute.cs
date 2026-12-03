using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubRouteTable
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualHubRouteTable.VirtualHubRouteTableRoute")]
    public class VirtualHubRouteTableRoute : azurerm.VirtualHubRouteTable.IVirtualHubRouteTableRoute
    {
        /// <summary>A list of destination addresses for this route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations VirtualHubRouteTable#destinations}
        /// </remarks>
        [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Destinations
        {
            get;
            set;
        }

        /// <summary>The type of destinations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations_type VirtualHubRouteTable#destinations_type}
        /// </remarks>
        [JsiiProperty(name: "destinationsType", typeJson: "{\"primitive\":\"string\"}")]
        public string DestinationsType
        {
            get;
            set;
        }

        /// <summary>The name which should be used for this route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#name VirtualHubRouteTable#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The next hop's resource ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop VirtualHubRouteTable#next_hop}
        /// </remarks>
        [JsiiProperty(name: "nextHop", typeJson: "{\"primitive\":\"string\"}")]
        public string NextHop
        {
            get;
            set;
        }

        /// <summary>The type of next hop.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop_type VirtualHubRouteTable#next_hop_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "nextHopType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NextHopType
        {
            get;
            set;
        }
    }
}
