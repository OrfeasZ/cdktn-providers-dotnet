using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FirewallPolicy
{
    [JsiiByValue(fqn: "azurerm.firewallPolicy.FirewallPolicyThreatIntelligenceAllowlistStruct")]
    public class FirewallPolicyThreatIntelligenceAllowlistStruct : azurerm.FirewallPolicy.IFirewallPolicyThreatIntelligenceAllowlistStruct
    {
        /// <summary>A list of FQDNs that will be skipped for threat detection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#fqdns FirewallPolicy#fqdns}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fqdns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Fqdns
        {
            get;
            set;
        }

        /// <summary>A list of IP addresses or CIDR ranges that will be skipped for threat detection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#ip_addresses FirewallPolicy#ip_addresses}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipAddresses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IpAddresses
        {
            get;
            set;
        }
    }
}
