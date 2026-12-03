using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorMetricAlert
{
    [JsiiInterface(nativeType: typeof(IMonitorMetricAlertDynamicCriteria), fullyQualifiedName: "azurerm.monitorMetricAlert.MonitorMetricAlertDynamicCriteria")]
    public interface IMonitorMetricAlertDynamicCriteria
    {
        /// <summary>The statistic that runs over the metric values.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#aggregation MonitorMetricAlert#aggregation}
        /// </remarks>
        [JsiiProperty(name: "aggregation", typeJson: "{\"primitive\":\"string\"}")]
        string Aggregation
        {
            get;
        }

        /// <summary>The extent of deviation required to trigger an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#alert_sensitivity MonitorMetricAlert#alert_sensitivity}
        /// </remarks>
        [JsiiProperty(name: "alertSensitivity", typeJson: "{\"primitive\":\"string\"}")]
        string AlertSensitivity
        {
            get;
        }

        /// <summary>One of the metric names to be monitored.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#metric_name MonitorMetricAlert#metric_name}
        /// </remarks>
        [JsiiProperty(name: "metricName", typeJson: "{\"primitive\":\"string\"}")]
        string MetricName
        {
            get;
        }

        /// <summary>One of the metric namespaces to be monitored.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#metric_namespace MonitorMetricAlert#metric_namespace}
        /// </remarks>
        [JsiiProperty(name: "metricNamespace", typeJson: "{\"primitive\":\"string\"}")]
        string MetricNamespace
        {
            get;
        }

        /// <summary>The criteria operator.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#operator MonitorMetricAlert#operator}
        /// </remarks>
        [JsiiProperty(name: "operator", typeJson: "{\"primitive\":\"string\"}")]
        string Operator
        {
            get;
        }

        /// <summary>dimension block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#dimension MonitorMetricAlert#dimension}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.MonitorMetricAlert.IMonitorMetricAlertDynamicCriteriaDimension" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "dimension", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.monitorMetricAlert.MonitorMetricAlertDynamicCriteriaDimension\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Dimension
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of violations to trigger an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#evaluation_failure_count MonitorMetricAlert#evaluation_failure_count}
        /// </remarks>
        [JsiiProperty(name: "evaluationFailureCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? EvaluationFailureCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of aggregated lookback points.</summary>
        /// <remarks>
        /// The lookback time window is calculated based on the aggregation granularity (<c>window_size</c>) and the selected number of aggregated points.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#evaluation_total_count MonitorMetricAlert#evaluation_total_count}
        /// </remarks>
        [JsiiProperty(name: "evaluationTotalCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? EvaluationTotalCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The [ISO8601](https://en.wikipedia.org/wiki/ISO_8601) date from which to start learning the metric historical data and calculate the dynamic thresholds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#ignore_data_before MonitorMetricAlert#ignore_data_before}
        /// </remarks>
        [JsiiProperty(name: "ignoreDataBefore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? IgnoreDataBefore
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether to skip the metric validation to allow creating an alert rule on a custom metric that isn't yet emitted.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#skip_metric_validation MonitorMetricAlert#skip_metric_validation}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "skipMetricValidation", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SkipMetricValidation
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorMetricAlertDynamicCriteria), fullyQualifiedName: "azurerm.monitorMetricAlert.MonitorMetricAlertDynamicCriteria")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorMetricAlert.IMonitorMetricAlertDynamicCriteria
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The statistic that runs over the metric values.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#aggregation MonitorMetricAlert#aggregation}
            /// </remarks>
            [JsiiProperty(name: "aggregation", typeJson: "{\"primitive\":\"string\"}")]
            public string Aggregation
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The extent of deviation required to trigger an alert.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#alert_sensitivity MonitorMetricAlert#alert_sensitivity}
            /// </remarks>
            [JsiiProperty(name: "alertSensitivity", typeJson: "{\"primitive\":\"string\"}")]
            public string AlertSensitivity
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>One of the metric names to be monitored.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#metric_name MonitorMetricAlert#metric_name}
            /// </remarks>
            [JsiiProperty(name: "metricName", typeJson: "{\"primitive\":\"string\"}")]
            public string MetricName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>One of the metric namespaces to be monitored.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#metric_namespace MonitorMetricAlert#metric_namespace}
            /// </remarks>
            [JsiiProperty(name: "metricNamespace", typeJson: "{\"primitive\":\"string\"}")]
            public string MetricNamespace
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The criteria operator.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#operator MonitorMetricAlert#operator}
            /// </remarks>
            [JsiiProperty(name: "operator", typeJson: "{\"primitive\":\"string\"}")]
            public string Operator
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>dimension block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#dimension MonitorMetricAlert#dimension}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.MonitorMetricAlert.IMonitorMetricAlertDynamicCriteriaDimension" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dimension", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.monitorMetricAlert.MonitorMetricAlertDynamicCriteriaDimension\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Dimension
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The number of violations to trigger an alert.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#evaluation_failure_count MonitorMetricAlert#evaluation_failure_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "evaluationFailureCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? EvaluationFailureCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of aggregated lookback points.</summary>
            /// <remarks>
            /// The lookback time window is calculated based on the aggregation granularity (<c>window_size</c>) and the selected number of aggregated points.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#evaluation_total_count MonitorMetricAlert#evaluation_total_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "evaluationTotalCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? EvaluationTotalCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The [ISO8601](https://en.wikipedia.org/wiki/ISO_8601) date from which to start learning the metric historical data and calculate the dynamic thresholds.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#ignore_data_before MonitorMetricAlert#ignore_data_before}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ignoreDataBefore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? IgnoreDataBefore
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether to skip the metric validation to allow creating an alert rule on a custom metric that isn't yet emitted.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_metric_alert#skip_metric_validation MonitorMetricAlert#skip_metric_validation}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "skipMetricValidation", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SkipMetricValidation
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
