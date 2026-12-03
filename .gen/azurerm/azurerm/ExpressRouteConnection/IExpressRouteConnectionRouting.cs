using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExpressRouteConnection
{
    [JsiiInterface(nativeType: typeof(IExpressRouteConnectionRouting), fullyQualifiedName: "azurerm.expressRouteConnection.ExpressRouteConnectionRouting")]
    public interface IExpressRouteConnectionRouting
    {
        /// <summary>The ID of the Virtual Hub Route Table associated with this Express Route Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#associated_route_table_id ExpressRouteConnection#associated_route_table_id}
        /// </remarks>
        [JsiiProperty(name: "associatedRouteTableId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AssociatedRouteTableId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Route Map associated with this Express Route Connection for inbound routes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#inbound_route_map_id ExpressRouteConnection#inbound_route_map_id}
        /// </remarks>
        [JsiiProperty(name: "inboundRouteMapId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? InboundRouteMapId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Route Map associated with this Express Route Connection for outbound routes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#outbound_route_map_id ExpressRouteConnection#outbound_route_map_id}
        /// </remarks>
        [JsiiProperty(name: "outboundRouteMapId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OutboundRouteMapId
        {
            get
            {
                return null;
            }
        }

        /// <summary>propagated_route_table block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#propagated_route_table ExpressRouteConnection#propagated_route_table}
        /// </remarks>
        [JsiiProperty(name: "propagatedRouteTable", typeJson: "{\"fqn\":\"azurerm.expressRouteConnection.ExpressRouteConnectionRoutingPropagatedRouteTable\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ExpressRouteConnection.IExpressRouteConnectionRoutingPropagatedRouteTable? PropagatedRouteTable
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IExpressRouteConnectionRouting), fullyQualifiedName: "azurerm.expressRouteConnection.ExpressRouteConnectionRouting")]
        internal sealed class _Proxy : DeputyBase, azurerm.ExpressRouteConnection.IExpressRouteConnectionRouting
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Virtual Hub Route Table associated with this Express Route Connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#associated_route_table_id ExpressRouteConnection#associated_route_table_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "associatedRouteTableId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AssociatedRouteTableId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Route Map associated with this Express Route Connection for inbound routes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#inbound_route_map_id ExpressRouteConnection#inbound_route_map_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "inboundRouteMapId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? InboundRouteMapId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Route Map associated with this Express Route Connection for outbound routes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#outbound_route_map_id ExpressRouteConnection#outbound_route_map_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "outboundRouteMapId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OutboundRouteMapId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>propagated_route_table block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#propagated_route_table ExpressRouteConnection#propagated_route_table}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "propagatedRouteTable", typeJson: "{\"fqn\":\"azurerm.expressRouteConnection.ExpressRouteConnectionRoutingPropagatedRouteTable\"}", isOptional: true)]
            public azurerm.ExpressRouteConnection.IExpressRouteConnectionRoutingPropagatedRouteTable? PropagatedRouteTable
            {
                get => GetInstanceProperty<azurerm.ExpressRouteConnection.IExpressRouteConnectionRoutingPropagatedRouteTable?>();
            }
        }
    }
}
