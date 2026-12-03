using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LbBackendAddressPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.lbBackendAddressPool.LbBackendAddressPoolTunnelInterface")]
    public class LbBackendAddressPoolTunnelInterface : azurerm.LbBackendAddressPool.ILbBackendAddressPoolTunnelInterface
    {
        /// <summary>The unique identifier of this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#identifier LbBackendAddressPool#identifier}
        /// </remarks>
        [JsiiProperty(name: "identifier", typeJson: "{\"primitive\":\"number\"}")]
        public double Identifier
        {
            get;
            set;
        }

        /// <summary>The port number that this Gateway Load Balancer Tunnel Interface listens to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#port LbBackendAddressPool#port}
        /// </remarks>
        [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
        public double Port
        {
            get;
            set;
        }

        /// <summary>The protocol used for this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#protocol LbBackendAddressPool#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }

        /// <summary>The traffic type of this Gateway Load Balancer Tunnel Interface.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_backend_address_pool#type LbBackendAddressPool#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
