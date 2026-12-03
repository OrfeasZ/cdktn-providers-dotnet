using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExpressRouteCircuit
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.expressRouteCircuit.ExpressRouteCircuitSku")]
    public class ExpressRouteCircuitSku : azurerm.ExpressRouteCircuit.IExpressRouteCircuitSku
    {
        /// <summary>The billing mode for bandwidth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#family ExpressRouteCircuit#family}
        /// </remarks>
        [JsiiProperty(name: "family", typeJson: "{\"primitive\":\"string\"}")]
        public string Family
        {
            get;
            set;
        }

        /// <summary>The service tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#tier ExpressRouteCircuit#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
        public string Tier
        {
            get;
            set;
        }
    }
}
