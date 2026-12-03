using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActivityLogAlert
{
    [JsiiByValue(fqn: "azurerm.monitorActivityLogAlert.MonitorActivityLogAlertCriteriaServiceHealth")]
    public class MonitorActivityLogAlertCriteriaServiceHealth : azurerm.MonitorActivityLogAlert.IMonitorActivityLogAlertCriteriaServiceHealth
    {
        /// <summary>Events this alert will monitor.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#events MonitorActivityLogAlert#events}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "events", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Events
        {
            get;
            set;
        }

        /// <summary>Locations this alert will monitor. For example, `West Europe`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#locations MonitorActivityLogAlert#locations}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "locations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Locations
        {
            get;
            set;
        }

        /// <summary>Services this alert will monitor. For example, `Activity Logs &amp; Alerts`, `Action Groups`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#services MonitorActivityLogAlert#services}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "services", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Services
        {
            get;
            set;
        }
    }
}
