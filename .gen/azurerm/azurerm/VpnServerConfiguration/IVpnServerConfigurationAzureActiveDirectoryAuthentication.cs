using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnServerConfiguration
{
    [JsiiInterface(nativeType: typeof(IVpnServerConfigurationAzureActiveDirectoryAuthentication), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationAzureActiveDirectoryAuthentication")]
    public interface IVpnServerConfigurationAzureActiveDirectoryAuthentication
    {
        /// <summary>The Audience which should be used for authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#audience VpnServerConfiguration#audience}
        /// </remarks>
        [JsiiProperty(name: "audience", typeJson: "{\"primitive\":\"string\"}")]
        string Audience
        {
            get;
        }

        /// <summary>The Issuer which should be used for authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#issuer VpnServerConfiguration#issuer}
        /// </remarks>
        [JsiiProperty(name: "issuer", typeJson: "{\"primitive\":\"string\"}")]
        string Issuer
        {
            get;
        }

        /// <summary>The Tenant which should be used for authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#tenant VpnServerConfiguration#tenant}
        /// </remarks>
        [JsiiProperty(name: "tenant", typeJson: "{\"primitive\":\"string\"}")]
        string Tenant
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnServerConfigurationAzureActiveDirectoryAuthentication), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationAzureActiveDirectoryAuthentication")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnServerConfiguration.IVpnServerConfigurationAzureActiveDirectoryAuthentication
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Audience which should be used for authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#audience VpnServerConfiguration#audience}
            /// </remarks>
            [JsiiProperty(name: "audience", typeJson: "{\"primitive\":\"string\"}")]
            public string Audience
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Issuer which should be used for authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#issuer VpnServerConfiguration#issuer}
            /// </remarks>
            [JsiiProperty(name: "issuer", typeJson: "{\"primitive\":\"string\"}")]
            public string Issuer
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Tenant which should be used for authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#tenant VpnServerConfiguration#tenant}
            /// </remarks>
            [JsiiProperty(name: "tenant", typeJson: "{\"primitive\":\"string\"}")]
            public string Tenant
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
