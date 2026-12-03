using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FirewallPolicy
{
    [JsiiInterface(nativeType: typeof(IFirewallPolicyThreatIntelligenceAllowlistStruct), fullyQualifiedName: "azurerm.firewallPolicy.FirewallPolicyThreatIntelligenceAllowlistStruct")]
    public interface IFirewallPolicyThreatIntelligenceAllowlistStruct
    {
        /// <summary>A list of FQDNs that will be skipped for threat detection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#fqdns FirewallPolicy#fqdns}
        /// </remarks>
        [JsiiProperty(name: "fqdns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Fqdns
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of IP addresses or CIDR ranges that will be skipped for threat detection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#ip_addresses FirewallPolicy#ip_addresses}
        /// </remarks>
        [JsiiProperty(name: "ipAddresses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? IpAddresses
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFirewallPolicyThreatIntelligenceAllowlistStruct), fullyQualifiedName: "azurerm.firewallPolicy.FirewallPolicyThreatIntelligenceAllowlistStruct")]
        internal sealed class _Proxy : DeputyBase, azurerm.FirewallPolicy.IFirewallPolicyThreatIntelligenceAllowlistStruct
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of FQDNs that will be skipped for threat detection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#fqdns FirewallPolicy#fqdns}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fqdns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Fqdns
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of IP addresses or CIDR ranges that will be skipped for threat detection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#ip_addresses FirewallPolicy#ip_addresses}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ipAddresses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? IpAddresses
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
