using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGatewayNatRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualNetworkGatewayNatRule.VirtualNetworkGatewayNatRuleInternalMapping")]
    public class VirtualNetworkGatewayNatRuleInternalMapping : azurerm.VirtualNetworkGatewayNatRule.IVirtualNetworkGatewayNatRuleInternalMapping
    {
        /// <summary>The string CIDR representing the address space for the Virtual Network Gateway NAT Rule internal mapping.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#address_space VirtualNetworkGatewayNatRule#address_space}
        /// </remarks>
        [JsiiProperty(name: "addressSpace", typeJson: "{\"primitive\":\"string\"}")]
        public string AddressSpace
        {
            get;
            set;
        }

        /// <summary>The single port range for the Virtual Network Gateway NAT Rule internal mapping.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway_nat_rule#port_range VirtualNetworkGatewayNatRule#port_range}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "portRange", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PortRange
        {
            get;
            set;
        }
    }
}
