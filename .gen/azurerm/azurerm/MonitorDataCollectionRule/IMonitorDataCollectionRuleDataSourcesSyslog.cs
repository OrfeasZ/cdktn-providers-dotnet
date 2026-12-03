using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesSyslog), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesSyslog")]
    public interface IMonitorDataCollectionRuleDataSourcesSyslog
    {
        /// <summary>A list of facility names. Use a wildcard `*` to collect logs for all facility names.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#facility_names MonitorDataCollectionRule#facility_names}
        /// </remarks>
        [JsiiProperty(name: "facilityNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] FacilityNames
        {
            get;
        }

        /// <summary>A list of log levels. Use a wildcard `*` to collect logs for all log levels.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#log_levels MonitorDataCollectionRule#log_levels}
        /// </remarks>
        [JsiiProperty(name: "logLevels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] LogLevels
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

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesSyslog), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesSyslog")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesSyslog
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of facility names. Use a wildcard `*` to collect logs for all facility names.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#facility_names MonitorDataCollectionRule#facility_names}
            /// </remarks>
            [JsiiProperty(name: "facilityNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] FacilityNames
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>A list of log levels. Use a wildcard `*` to collect logs for all log levels.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#log_levels MonitorDataCollectionRule#log_levels}
            /// </remarks>
            [JsiiProperty(name: "logLevels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] LogLevels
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
