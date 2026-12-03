using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FirewallApplicationRuleCollection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.firewallApplicationRuleCollection.FirewallApplicationRuleCollectionRuleProtocol")]
    public class FirewallApplicationRuleCollectionRuleProtocol : azurerm.FirewallApplicationRuleCollection.IFirewallApplicationRuleCollectionRuleProtocol
    {
        /// <summary>A port for the connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#port FirewallApplicationRuleCollection#port}
        /// </remarks>
        [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
        public double Port
        {
            get;
            set;
        }

        /// <summary>The type of connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#type FirewallApplicationRuleCollection#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
