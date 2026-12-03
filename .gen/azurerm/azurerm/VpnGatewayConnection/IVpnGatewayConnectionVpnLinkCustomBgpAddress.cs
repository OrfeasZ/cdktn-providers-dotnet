using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnGatewayConnection
{
    [JsiiInterface(nativeType: typeof(IVpnGatewayConnectionVpnLinkCustomBgpAddress), fullyQualifiedName: "azurerm.vpnGatewayConnection.VpnGatewayConnectionVpnLinkCustomBgpAddress")]
    public interface IVpnGatewayConnectionVpnLinkCustomBgpAddress
    {
        /// <summary>The custom BGP IP address which belongs to the IP Configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ip_address VpnGatewayConnection#ip_address}
        /// </remarks>
        [JsiiProperty(name: "ipAddress", typeJson: "{\"primitive\":\"string\"}")]
        string IpAddress
        {
            get;
        }

        /// <summary>The ID of the IP Configuration which belongs to the VPN Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ip_configuration_id VpnGatewayConnection#ip_configuration_id}
        /// </remarks>
        [JsiiProperty(name: "ipConfigurationId", typeJson: "{\"primitive\":\"string\"}")]
        string IpConfigurationId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnGatewayConnectionVpnLinkCustomBgpAddress), fullyQualifiedName: "azurerm.vpnGatewayConnection.VpnGatewayConnectionVpnLinkCustomBgpAddress")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnGatewayConnection.IVpnGatewayConnectionVpnLinkCustomBgpAddress
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The custom BGP IP address which belongs to the IP Configuration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ip_address VpnGatewayConnection#ip_address}
            /// </remarks>
            [JsiiProperty(name: "ipAddress", typeJson: "{\"primitive\":\"string\"}")]
            public string IpAddress
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the IP Configuration which belongs to the VPN Gateway.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ip_configuration_id VpnGatewayConnection#ip_configuration_id}
            /// </remarks>
            [JsiiProperty(name: "ipConfigurationId", typeJson: "{\"primitive\":\"string\"}")]
            public string IpConfigurationId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
