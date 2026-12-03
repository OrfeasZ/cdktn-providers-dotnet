using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorMetricAlert
{
    [JsiiInterface(nativeType: typeof(IMonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria), fullyQualifiedName: "azurerm.monitorMetricAlert.MonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria")]
    public interface IMonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria
    {
        /// <summary>The ID of the Application Insights Resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#component_id MonitorMetricAlert#component_id}
        /// </remarks>
        [JsiiProperty(name: "componentId", typeJson: "{\"primitive\":\"string\"}")]
        string ComponentId
        {
            get;
        }

        /// <summary>The number of failed locations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#failed_location_count MonitorMetricAlert#failed_location_count}
        /// </remarks>
        [JsiiProperty(name: "failedLocationCount", typeJson: "{\"primitive\":\"number\"}")]
        double FailedLocationCount
        {
            get;
        }

        /// <summary>The ID of the Application Insights Web Test.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#web_test_id MonitorMetricAlert#web_test_id}
        /// </remarks>
        [JsiiProperty(name: "webTestId", typeJson: "{\"primitive\":\"string\"}")]
        string WebTestId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria), fullyQualifiedName: "azurerm.monitorMetricAlert.MonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorMetricAlert.IMonitorMetricAlertApplicationInsightsWebTestLocationAvailabilityCriteria
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Application Insights Resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#component_id MonitorMetricAlert#component_id}
            /// </remarks>
            [JsiiProperty(name: "componentId", typeJson: "{\"primitive\":\"string\"}")]
            public string ComponentId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The number of failed locations.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#failed_location_count MonitorMetricAlert#failed_location_count}
            /// </remarks>
            [JsiiProperty(name: "failedLocationCount", typeJson: "{\"primitive\":\"number\"}")]
            public double FailedLocationCount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The ID of the Application Insights Web Test.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#web_test_id MonitorMetricAlert#web_test_id}
            /// </remarks>
            [JsiiProperty(name: "webTestId", typeJson: "{\"primitive\":\"string\"}")]
            public string WebTestId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
