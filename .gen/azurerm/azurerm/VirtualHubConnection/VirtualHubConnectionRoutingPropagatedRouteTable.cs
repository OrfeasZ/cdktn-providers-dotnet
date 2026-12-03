using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubConnection
{
    [JsiiByValue(fqn: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingPropagatedRouteTable")]
    public class VirtualHubConnectionRoutingPropagatedRouteTable : azurerm.VirtualHubConnection.IVirtualHubConnectionRoutingPropagatedRouteTable
    {
        /// <summary>The list of labels to assign to this Route Table.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#labels VirtualHubConnection#labels}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "labels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Labels
        {
            get;
            set;
        }

        /// <summary>A list of Route Table IDs to be associated with this Virtual Hub Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#route_table_ids VirtualHubConnection#route_table_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "routeTableIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? RouteTableIds
        {
            get;
            set;
        }
    }
}
