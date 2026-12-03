using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FirewallApplicationRuleCollection
{
    [JsiiInterface(nativeType: typeof(IFirewallApplicationRuleCollectionRuleProtocol), fullyQualifiedName: "azurerm.firewallApplicationRuleCollection.FirewallApplicationRuleCollectionRuleProtocol")]
    public interface IFirewallApplicationRuleCollectionRuleProtocol
    {
        /// <summary>A port for the connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#port FirewallApplicationRuleCollection#port}
        /// </remarks>
        [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
        double Port
        {
            get;
        }

        /// <summary>The type of connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#type FirewallApplicationRuleCollection#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IFirewallApplicationRuleCollectionRuleProtocol), fullyQualifiedName: "azurerm.firewallApplicationRuleCollection.FirewallApplicationRuleCollectionRuleProtocol")]
        internal sealed class _Proxy : DeputyBase, azurerm.FirewallApplicationRuleCollection.IFirewallApplicationRuleCollectionRuleProtocol
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A port for the connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#port FirewallApplicationRuleCollection#port}
            /// </remarks>
            [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
            public double Port
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The type of connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_application_rule_collection#type FirewallApplicationRuleCollection#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
