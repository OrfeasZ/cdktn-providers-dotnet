using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorSmartDetectorAlertRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorSmartDetectorAlertRule.MonitorSmartDetectorAlertRuleActionGroup")]
    public class MonitorSmartDetectorAlertRuleActionGroup : azurerm.MonitorSmartDetectorAlertRule.IMonitorSmartDetectorAlertRuleActionGroup
    {
        /// <summary>The action group IDs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_smart_detector_alert_rule#ids MonitorSmartDetectorAlertRule#ids}
        /// </remarks>
        [JsiiProperty(name: "ids", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Ids
        {
            get;
            set;
        }

        /// <summary>A custom email subject if Email Receiver is specified in Monitor Action Group resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_smart_detector_alert_rule#email_subject MonitorSmartDetectorAlertRule#email_subject}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "emailSubject", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EmailSubject
        {
            get;
            set;
        }

        /// <summary>A JSON String which Specifies the custom webhook payload if Webhook Receiver is specified in Monitor Action Group resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_smart_detector_alert_rule#webhook_payload MonitorSmartDetectorAlertRule#webhook_payload}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "webhookPayload", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? WebhookPayload
        {
            get;
            set;
        }
    }
}
