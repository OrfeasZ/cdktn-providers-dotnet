using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExpressRouteConnection
{
    [JsiiByValue(fqn: "azurerm.expressRouteConnection.ExpressRouteConnectionRoutingPropagatedRouteTable")]
    public class ExpressRouteConnectionRoutingPropagatedRouteTable : azurerm.ExpressRouteConnection.IExpressRouteConnectionRoutingPropagatedRouteTable
    {
        /// <summary>The list of labels to logically group Route Tables.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#labels ExpressRouteConnection#labels}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "labels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Labels
        {
            get;
            set;
        }

        /// <summary>A list of IDs of the Virtual Hub Route Table to propagate routes from Express Route Connection to the Route Table.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_connection#route_table_ids ExpressRouteConnection#route_table_ids}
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
