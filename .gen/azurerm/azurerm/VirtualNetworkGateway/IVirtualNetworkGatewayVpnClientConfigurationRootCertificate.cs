using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGateway
{
    [JsiiInterface(nativeType: typeof(IVirtualNetworkGatewayVpnClientConfigurationRootCertificate), fullyQualifiedName: "azurerm.virtualNetworkGateway.VirtualNetworkGatewayVpnClientConfigurationRootCertificate")]
    public interface IVirtualNetworkGatewayVpnClientConfigurationRootCertificate
    {
        /// <summary>A user-defined name of the root certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#name VirtualNetworkGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The public certificate of the root certificate authority.</summary>
        /// <remarks>
        /// The certificate must be provided in Base-64 encoded X.509 format (PEM). In particular, this argument <em>must not</em> include the <c>-----BEGIN CERTIFICATE-----</c> or <c>-----END CERTIFICATE-----</c> markers, nor any newlines.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#public_cert_data VirtualNetworkGateway#public_cert_data}
        /// </remarks>
        [JsiiProperty(name: "publicCertData", typeJson: "{\"primitive\":\"string\"}")]
        string PublicCertData
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualNetworkGatewayVpnClientConfigurationRootCertificate), fullyQualifiedName: "azurerm.virtualNetworkGateway.VirtualNetworkGatewayVpnClientConfigurationRootCertificate")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualNetworkGateway.IVirtualNetworkGatewayVpnClientConfigurationRootCertificate
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A user-defined name of the root certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#name VirtualNetworkGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The public certificate of the root certificate authority.</summary>
            /// <remarks>
            /// The certificate must be provided in Base-64 encoded X.509 format (PEM). In particular, this argument <em>must not</em> include the <c>-----BEGIN CERTIFICATE-----</c> or <c>-----END CERTIFICATE-----</c> markers, nor any newlines.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#public_cert_data VirtualNetworkGateway#public_cert_data}
            /// </remarks>
            [JsiiProperty(name: "publicCertData", typeJson: "{\"primitive\":\"string\"}")]
            public string PublicCertData
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
