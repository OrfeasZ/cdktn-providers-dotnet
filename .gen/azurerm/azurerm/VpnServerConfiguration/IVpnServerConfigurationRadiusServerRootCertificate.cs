using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnServerConfiguration
{
    [JsiiInterface(nativeType: typeof(IVpnServerConfigurationRadiusServerRootCertificate), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationRadiusServerRootCertificate")]
    public interface IVpnServerConfigurationRadiusServerRootCertificate
    {
        /// <summary>A name used to uniquely identify this certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#name VpnServerConfiguration#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Public Key Data associated with the Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#public_cert_data VpnServerConfiguration#public_cert_data}
        /// </remarks>
        [JsiiProperty(name: "publicCertData", typeJson: "{\"primitive\":\"string\"}")]
        string PublicCertData
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnServerConfigurationRadiusServerRootCertificate), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationRadiusServerRootCertificate")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnServerConfiguration.IVpnServerConfigurationRadiusServerRootCertificate
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A name used to uniquely identify this certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#name VpnServerConfiguration#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Public Key Data associated with the Certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#public_cert_data VpnServerConfiguration#public_cert_data}
            /// </remarks>
            [JsiiProperty(name: "publicCertData", typeJson: "{\"primitive\":\"string\"}")]
            public string PublicCertData
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
