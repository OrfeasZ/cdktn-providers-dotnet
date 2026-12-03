using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExpressRouteCircuit
{
    [JsiiInterface(nativeType: typeof(IExpressRouteCircuitSku), fullyQualifiedName: "azurerm.expressRouteCircuit.ExpressRouteCircuitSku")]
    public interface IExpressRouteCircuitSku
    {
        /// <summary>The billing mode for bandwidth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#family ExpressRouteCircuit#family}
        /// </remarks>
        [JsiiProperty(name: "family", typeJson: "{\"primitive\":\"string\"}")]
        string Family
        {
            get;
        }

        /// <summary>The service tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#tier ExpressRouteCircuit#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
        string Tier
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IExpressRouteCircuitSku), fullyQualifiedName: "azurerm.expressRouteCircuit.ExpressRouteCircuitSku")]
        internal sealed class _Proxy : DeputyBase, azurerm.ExpressRouteCircuit.IExpressRouteCircuitSku
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The billing mode for bandwidth.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#family ExpressRouteCircuit#family}
            /// </remarks>
            [JsiiProperty(name: "family", typeJson: "{\"primitive\":\"string\"}")]
            public string Family
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The service tier.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/express_route_circuit#tier ExpressRouteCircuit#tier}
            /// </remarks>
            [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
            public string Tier
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
