using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActivityLogAlert
{
    [JsiiByValue(fqn: "azurerm.monitorActivityLogAlert.MonitorActivityLogAlertCriteriaResourceHealth")]
    public class MonitorActivityLogAlertCriteriaResourceHealth : azurerm.MonitorActivityLogAlert.IMonitorActivityLogAlertCriteriaResourceHealth
    {
        /// <summary>The current resource health statuses that will log an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#current MonitorActivityLogAlert#current}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "current", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Current
        {
            get;
            set;
        }

        /// <summary>The previous resource health statuses that will log an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#previous MonitorActivityLogAlert#previous}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "previous", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Previous
        {
            get;
            set;
        }

        /// <summary>The reason that will log an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#reason MonitorActivityLogAlert#reason}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "reason", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Reason
        {
            get;
            set;
        }
    }
}
