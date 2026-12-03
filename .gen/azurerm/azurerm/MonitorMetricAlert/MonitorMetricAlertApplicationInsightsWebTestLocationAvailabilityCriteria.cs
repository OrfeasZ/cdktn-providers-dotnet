using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorMetricAlert
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorMetricAlert.MonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria")]
    public class MonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria : azurerm.MonitorMetricAlert.IMonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria
    {
        /// <summary>The ID of the Application Insights Resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#component_id MonitorMetricAlert#component_id}
        /// </remarks>
        [JsiiProperty(name: "componentId", typeJson: "{\"primitive\":\"string\"}")]
        public string ComponentId
        {
            get;
            set;
        }

        /// <summary>The number of failed locations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#failed_location_count MonitorMetricAlert#failed_location_count}
        /// </remarks>
        [JsiiProperty(name: "failedLocationCount", typeJson: "{\"primitive\":\"number\"}")]
        public double FailedLocationCount
        {
            get;
            set;
        }

        /// <summary>The ID of the Application Insights Web Test.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#web_test_id MonitorMetricAlert#web_test_id}
        /// </remarks>
        [JsiiProperty(name: "webTestId", typeJson: "{\"primitive\":\"string\"}")]
        public string WebTestId
        {
            get;
            set;
        }
    }
}
