using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGatewayNatRule
{
    [JsiiInterface(nativeType: typeof(IVirtualNetworkGatewayNatRuleExternalMapping), fullyQualifiedName: "azurerm.virtualNetworkGatewayNatRule.VirtualNetworkGatewayNatRuleExternalMapping")]
    public interface IVirtualNetworkGatewayNatRuleExternalMapping
    {
        /// <summary>The string CIDR representing the address space for the Virtual Network Gateway NAT Rule external mapping.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#address_space VirtualNetworkGatewayNatRule#address_space}
        /// </remarks>
        [JsiiProperty(name: "addressSpace", typeJson: "{\"primitive\":\"string\"}")]
        string AddressSpace
        {
            get;
        }

        /// <summary>The single port range for the Virtual Network Gateway NAT Rule external mapping.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#port_range VirtualNetworkGatewayNatRule#port_range}
        /// </remarks>
        [JsiiProperty(name: "portRange", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PortRange
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualNetworkGatewayNatRuleExternalMapping), fullyQualifiedName: "azurerm.virtualNetworkGatewayNatRule.VirtualNetworkGatewayNatRuleExternalMapping")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualNetworkGatewayNatRule.IVirtualNetworkGatewayNatRuleExternalMapping
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The string CIDR representing the address space for the Virtual Network Gateway NAT Rule external mapping.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#address_space VirtualNetworkGatewayNatRule#address_space}
            /// </remarks>
            [JsiiProperty(name: "addressSpace", typeJson: "{\"primitive\":\"string\"}")]
            public string AddressSpace
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The single port range for the Virtual Network Gateway NAT Rule external mapping.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#port_range VirtualNetworkGatewayNatRule#port_range}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "portRange", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PortRange
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
