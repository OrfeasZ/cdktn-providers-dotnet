using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesExtension), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesExtension")]
    public interface IMonitorDataCollectionRuleDataSourcesExtension
    {
        /// <summary>The name of the VM extension.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#extension_name MonitorDataCollectionRule#extension_name}
        /// </remarks>
        [JsiiProperty(name: "extensionName", typeJson: "{\"primitive\":\"string\"}")]
        string ExtensionName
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

        /// <summary>A JSON String which specifies the extension setting.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#extension_json MonitorDataCollectionRule#extension_json}
        /// </remarks>
        [JsiiProperty(name: "extensionJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExtensionJson
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of data sources this extension needs data from.</summary>
        /// <remarks>
        /// An item should be a name of a supported data source which produces only one stream. Supported data sources type: <c>performance_counter</c>, <c>windows_event_log</c>, and <c>syslog</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#input_data_sources MonitorDataCollectionRule#input_data_sources}
        /// </remarks>
        [JsiiProperty(name: "inputDataSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? InputDataSources
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesExtension), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesExtension")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesExtension
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the VM extension.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#extension_name MonitorDataCollectionRule#extension_name}
            /// </remarks>
            [JsiiProperty(name: "extensionName", typeJson: "{\"primitive\":\"string\"}")]
            public string ExtensionName
            {
                get => GetInstanceProperty<string>()!;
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

            /// <summary>A JSON String which specifies the extension setting.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#extension_json MonitorDataCollectionRule#extension_json}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "extensionJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExtensionJson
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A list of data sources this extension needs data from.</summary>
            /// <remarks>
            /// An item should be a name of a supported data source which produces only one stream. Supported data sources type: <c>performance_counter</c>, <c>windows_event_log</c>, and <c>syslog</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#input_data_sources MonitorDataCollectionRule#input_data_sources}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "inputDataSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? InputDataSources
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
