using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnServerConfiguration
{
    [JsiiInterface(nativeType: typeof(IVpnServerConfigurationRadiusServer), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationRadiusServer")]
    public interface IVpnServerConfigurationRadiusServer
    {
        /// <summary>The Address of the Radius Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#address VpnServerConfiguration#address}
        /// </remarks>
        [JsiiProperty(name: "address", typeJson: "{\"primitive\":\"string\"}")]
        string Address
        {
            get;
        }

        /// <summary>The Score of the Radius Server determines the priority of the server. Ranges from 1 to 30.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#score VpnServerConfiguration#score}
        /// </remarks>
        [JsiiProperty(name: "score", typeJson: "{\"primitive\":\"number\"}")]
        double Score
        {
            get;
        }

        /// <summary>The Secret used to communicate with the Radius Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#secret VpnServerConfiguration#secret}
        /// </remarks>
        [JsiiProperty(name: "secret", typeJson: "{\"primitive\":\"string\"}")]
        string Secret
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnServerConfigurationRadiusServer), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationRadiusServer")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnServerConfiguration.IVpnServerConfigurationRadiusServer
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Address of the Radius Server.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#address VpnServerConfiguration#address}
            /// </remarks>
            [JsiiProperty(name: "address", typeJson: "{\"primitive\":\"string\"}")]
            public string Address
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Score of the Radius Server determines the priority of the server. Ranges from 1 to 30.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#score VpnServerConfiguration#score}
            /// </remarks>
            [JsiiProperty(name: "score", typeJson: "{\"primitive\":\"number\"}")]
            public double Score
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The Secret used to communicate with the Radius Server.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#secret VpnServerConfiguration#secret}
            /// </remarks>
            [JsiiProperty(name: "secret", typeJson: "{\"primitive\":\"string\"}")]
            public string Secret
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
