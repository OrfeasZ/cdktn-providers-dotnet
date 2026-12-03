using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubConnection
{
    [JsiiInterface(nativeType: typeof(IVirtualHubConnectionRoutingPropagatedRouteTable), fullyQualifiedName: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingPropagatedRouteTable")]
    public interface IVirtualHubConnectionRoutingPropagatedRouteTable
    {
        /// <summary>The list of labels to assign to this Route Table.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#labels VirtualHubConnection#labels}
        /// </remarks>
        [JsiiProperty(name: "labels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Labels
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of Route Table IDs to be associated with this Virtual Hub Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#route_table_ids VirtualHubConnection#route_table_ids}
        /// </remarks>
        [JsiiProperty(name: "routeTableIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? RouteTableIds
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualHubConnectionRoutingPropagatedRouteTable), fullyQualifiedName: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingPropagatedRouteTable")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualHubConnection.IVirtualHubConnectionRoutingPropagatedRouteTable
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The list of labels to assign to this Route Table.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#labels VirtualHubConnection#labels}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "labels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Labels
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of Route Table IDs to be associated with this Virtual Hub Connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#route_table_ids VirtualHubConnection#route_table_ids}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "routeTableIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? RouteTableIds
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
