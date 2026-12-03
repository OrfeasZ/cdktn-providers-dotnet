using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGatewayConnection
{
    [JsiiInterface(nativeType: typeof(IVirtualNetworkGatewayConnectionCustomBgpAddresses), fullyQualifiedName: "azurerm.virtualNetworkGatewayConnection.VirtualNetworkGatewayConnectionCustomBgpAddresses")]
    public interface IVirtualNetworkGatewayConnectionCustomBgpAddresses
    {
        /// <summary>Single IP address that is part of the `azurerm_virtual_network_gateway` ip_configuration (first one).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_connection#primary VirtualNetworkGatewayConnection#primary}
        /// </remarks>
        [JsiiProperty(name: "primary", typeJson: "{\"primitive\":\"string\"}")]
        string Primary
        {
            get;
        }

        /// <summary>Single IP address that is part of the `azurerm_virtual_network_gateway` ip_configuration (second one).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_connection#secondary VirtualNetworkGatewayConnection#secondary}
        /// </remarks>
        [JsiiProperty(name: "secondary", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Secondary
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualNetworkGatewayConnectionCustomBgpAddresses), fullyQualifiedName: "azurerm.virtualNetworkGatewayConnection.VirtualNetworkGatewayConnectionCustomBgpAddresses")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualNetworkGatewayConnection.IVirtualNetworkGatewayConnectionCustomBgpAddresses
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Single IP address that is part of the `azurerm_virtual_network_gateway` ip_configuration (first one).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_connection#primary VirtualNetworkGatewayConnection#primary}
            /// </remarks>
            [JsiiProperty(name: "primary", typeJson: "{\"primitive\":\"string\"}")]
            public string Primary
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Single IP address that is part of the `azurerm_virtual_network_gateway` ip_configuration (second one).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_connection#secondary VirtualNetworkGatewayConnection#secondary}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "secondary", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Secondary
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
