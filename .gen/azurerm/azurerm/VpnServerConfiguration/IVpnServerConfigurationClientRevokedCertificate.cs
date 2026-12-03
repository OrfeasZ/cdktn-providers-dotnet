using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnServerConfiguration
{
    [JsiiInterface(nativeType: typeof(IVpnServerConfigurationClientRevokedCertificate), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationClientRevokedCertificate")]
    public interface IVpnServerConfigurationClientRevokedCertificate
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

        /// <summary>The Thumbprint of the Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#thumbprint VpnServerConfiguration#thumbprint}
        /// </remarks>
        [JsiiProperty(name: "thumbprint", typeJson: "{\"primitive\":\"string\"}")]
        string Thumbprint
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnServerConfigurationClientRevokedCertificate), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationClientRevokedCertificate")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnServerConfiguration.IVpnServerConfigurationClientRevokedCertificate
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

            /// <summary>The Thumbprint of the Certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#thumbprint VpnServerConfiguration#thumbprint}
            /// </remarks>
            [JsiiProperty(name: "thumbprint", typeJson: "{\"primitive\":\"string\"}")]
            public string Thumbprint
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
