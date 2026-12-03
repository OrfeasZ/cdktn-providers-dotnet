using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubRouteTable
{
    [JsiiInterface(nativeType: typeof(IVirtualHubRouteTableRoute), fullyQualifiedName: "azurerm.virtualHubRouteTable.VirtualHubRouteTableRoute")]
    public interface IVirtualHubRouteTableRoute
    {
        /// <summary>A list of destination addresses for this route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations VirtualHubRouteTable#destinations}
        /// </remarks>
        [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Destinations
        {
            get;
        }

        /// <summary>The type of destinations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations_type VirtualHubRouteTable#destinations_type}
        /// </remarks>
        [JsiiProperty(name: "destinationsType", typeJson: "{\"primitive\":\"string\"}")]
        string DestinationsType
        {
            get;
        }

        /// <summary>The name which should be used for this route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#name VirtualHubRouteTable#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The next hop's resource ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop VirtualHubRouteTable#next_hop}
        /// </remarks>
        [JsiiProperty(name: "nextHop", typeJson: "{\"primitive\":\"string\"}")]
        string NextHop
        {
            get;
        }

        /// <summary>The type of next hop.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop_type VirtualHubRouteTable#next_hop_type}
        /// </remarks>
        [JsiiProperty(name: "nextHopType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NextHopType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualHubRouteTableRoute), fullyQualifiedName: "azurerm.virtualHubRouteTable.VirtualHubRouteTableRoute")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualHubRouteTable.IVirtualHubRouteTableRoute
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of destination addresses for this route.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations VirtualHubRouteTable#destinations}
            /// </remarks>
            [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Destinations
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The type of destinations.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#destinations_type VirtualHubRouteTable#destinations_type}
            /// </remarks>
            [JsiiProperty(name: "destinationsType", typeJson: "{\"primitive\":\"string\"}")]
            public string DestinationsType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name which should be used for this route.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#name VirtualHubRouteTable#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The next hop's resource ID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop VirtualHubRouteTable#next_hop}
            /// </remarks>
            [JsiiProperty(name: "nextHop", typeJson: "{\"primitive\":\"string\"}")]
            public string NextHop
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of next hop.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_route_table#next_hop_type VirtualHubRouteTable#next_hop_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nextHopType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NextHopType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
