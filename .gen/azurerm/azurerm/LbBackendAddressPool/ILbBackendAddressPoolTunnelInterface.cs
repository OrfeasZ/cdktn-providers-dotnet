using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LbBackendAddressPool
{
    [JsiiInterface(nativeType: typeof(ILbBackendAddressPoolTunnelInterface), fullyQualifiedName: "azurerm.lbBackendAddressPool.LbBackendAddressPoolTunnelInterface")]
    public interface ILbBackendAddressPoolTunnelInterface
    {
        /// <summary>The unique identifier of this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#identifier LbBackendAddressPool#identifier}
        /// </remarks>
        [JsiiProperty(name: "identifier", typeJson: "{\"primitive\":\"number\"}")]
        double Identifier
        {
            get;
        }

        /// <summary>The port number that this Gateway Load Balancer Tunnel Interface listens to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#port LbBackendAddressPool#port}
        /// </remarks>
        [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
        double Port
        {
            get;
        }

        /// <summary>The protocol used for this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#protocol LbBackendAddressPool#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        string Protocol
        {
            get;
        }

        /// <summary>The traffic type of this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#type LbBackendAddressPool#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ILbBackendAddressPoolTunnelInterface), fullyQualifiedName: "azurerm.lbBackendAddressPool.LbBackendAddressPoolTunnelInterface")]
        internal sealed class _Proxy : DeputyBase, azurerm.LbBackendAddressPool.ILbBackendAddressPoolTunnelInterface
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The unique identifier of this Gateway Load Balancer Tunnel Interface.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#identifier LbBackendAddressPool#identifier}
            /// </remarks>
            [JsiiProperty(name: "identifier", typeJson: "{\"primitive\":\"number\"}")]
            public double Identifier
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The port number that this Gateway Load Balancer Tunnel Interface listens to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#port LbBackendAddressPool#port}
            /// </remarks>
            [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
            public double Port
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The protocol used for this Gateway Load Balancer Tunnel Interface.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#protocol LbBackendAddressPool#protocol}
            /// </remarks>
            [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
            public string Protocol
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The traffic type of this Gateway Load Balancer Tunnel Interface.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#type LbBackendAddressPool#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
