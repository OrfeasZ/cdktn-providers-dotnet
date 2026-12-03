using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorScheduledQueryRulesAlert
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorScheduledQueryRulesAlert.MonitorScheduledQueryRulesAlertAction")]
    public class MonitorScheduledQueryRulesAlertAction : azurerm.MonitorScheduledQueryRulesAlert.IMonitorScheduledQueryRulesAlertAction
    {
        /// <summary>List of action group reference resource IDs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_scheduled_query_rules_alert#action_group MonitorScheduledQueryRulesAlert#action_group}
        /// </remarks>
        [JsiiProperty(name: "actionGroup", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] ActionGroup
        {
            get;
            set;
        }

        /// <summary>Custom payload to be sent for all webhook payloads in alerting action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_scheduled_query_rules_alert#custom_webhook_payload MonitorScheduledQueryRulesAlert#custom_webhook_payload}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customWebhookPayload", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomWebhookPayload
        {
            get;
            set;
        }

        /// <summary>Custom subject override for all email IDs in Azure action group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_scheduled_query_rules_alert#email_subject MonitorScheduledQueryRulesAlert#email_subject}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "emailSubject", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EmailSubject
        {
            get;
            set;
        }
    }
}
