using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesPerformanceCounter), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesPerformanceCounter")]
    public interface IMonitorDataCollectionRuleDataSourcesPerformanceCounter
    {
        /// <summary>A list of specifier names of the performance counters you want to collect.</summary>
        /// <remarks>
        /// To get a list of performance counters on Windows, run the command <c>typeperf</c>. See <a href="https://learn.microsoft.com/azure/azure-monitor/agents/data-sources-performance-counters#configure-performance-counters">this document</a> for more information.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#counter_specifiers MonitorDataCollectionRule#counter_specifiers}
        /// </remarks>
        [JsiiProperty(name: "counterSpecifiers", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] CounterSpecifiers
        {
            get;
        }

        /// <summary>The name which should be used for this data source.</summary>
        /// <remarks>
        /// This name should be unique across all data sources regardless of type within the Data Collection Rule.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#name MonitorDataCollectionRule#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The number of seconds between consecutive counter measurements (samples).</summary>
        /// <remarks>
        /// <c>sampling_frequency_in_seconds</c> must be equal to <c>60</c> seconds for counters collected with <c>Microsoft-InsightsMetrics</c> stream.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#sampling_frequency_in_seconds MonitorDataCollectionRule#sampling_frequency_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "samplingFrequencyInSeconds", typeJson: "{\"primitive\":\"number\"}")]
        double SamplingFrequencyInSeconds
        {
            get;
        }

        /// <summary>A list of streams that this data source will be sent to.</summary>
        /// <remarks>
        /// A stream indicates what schema will be used for this data and usually what table in Log Analytics the data will be sent to.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#streams MonitorDataCollectionRule#streams}
        /// </remarks>
        [JsiiProperty(name: "streams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Streams
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesPerformanceCounter), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesPerformanceCounter")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesPerformanceCounter
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of specifier names of the performance counters you want to collect.</summary>
            /// <remarks>
            /// To get a list of performance counters on Windows, run the command <c>typeperf</c>. See <a href="https://learn.microsoft.com/azure/azure-monitor/agents/data-sources-performance-counters#configure-performance-counters">this document</a> for more information.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#counter_specifiers MonitorDataCollectionRule#counter_specifiers}
            /// </remarks>
            [JsiiProperty(name: "counterSpecifiers", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] CounterSpecifiers
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The name which should be used for this data source.</summary>
            /// <remarks>
            /// This name should be unique across all data sources regardless of type within the Data Collection Rule.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#name MonitorDataCollectionRule#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The number of seconds between consecutive counter measurements (samples).</summary>
            /// <remarks>
            /// <c>sampling_frequency_in_seconds</c> must be equal to <c>60</c> seconds for counters collected with <c>Microsoft-InsightsMetrics</c> stream.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#sampling_frequency_in_seconds MonitorDataCollectionRule#sampling_frequency_in_seconds}
            /// </remarks>
            [JsiiProperty(name: "samplingFrequencyInSeconds", typeJson: "{\"primitive\":\"number\"}")]
            public double SamplingFrequencyInSeconds
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>A list of streams that this data source will be sent to.</summary>
            /// <remarks>
            /// A stream indicates what schema will be used for this data and usually what table in Log Analytics the data will be sent to.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#streams MonitorDataCollectionRule#streams}
            /// </remarks>
            [JsiiProperty(name: "streams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Streams
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
