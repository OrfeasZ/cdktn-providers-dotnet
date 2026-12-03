using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SentinelAutomationRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.sentinelAutomationRule.SentinelAutomationRuleActionPlaybook")]
    public class SentinelAutomationRuleActionPlaybook : azurerm.SentinelAutomationRule.ISentinelAutomationRuleActionPlaybook
    {
        /// <summary>The ID of the Logic App that defines the playbook's logic.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_automation_rule#logic_app_id SentinelAutomationRule#logic_app_id}
        /// </remarks>
        [JsiiProperty(name: "logicAppId", typeJson: "{\"primitive\":\"string\"}")]
        public string LogicAppId
        {
            get;
            set;
        }

        /// <summary>The execution order of this action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_automation_rule#order SentinelAutomationRule#order}
        /// </remarks>
        [JsiiProperty(name: "order", typeJson: "{\"primitive\":\"number\"}")]
        public double Order
        {
            get;
            set;
        }

        /// <summary>The ID of the Tenant that owns the playbook.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_automation_rule#tenant_id SentinelAutomationRule#tenant_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TenantId
        {
            get;
            set;
        }
    }
}
