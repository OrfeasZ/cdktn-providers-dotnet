using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDataFlow), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataFlow")]
    public interface IMonitorDataCollectionRuleDataFlow
    {
        /// <summary>A list of destination names. An `azure_monitor_metrics` data source only allows for stream of kind `Microsoft-InsightsMetrics`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#destinations MonitorDataCollectionRule#destinations}
        /// </remarks>
        [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Destinations
        {
            get;
        }

        /// <summary>A list of streams.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#streams MonitorDataCollectionRule#streams}
        /// </remarks>
        [JsiiProperty(name: "streams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Streams
        {
            get;
        }

        /// <summary>The built-in transform to transform stream data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#built_in_transform MonitorDataCollectionRule#built_in_transform}
        /// </remarks>
        [JsiiProperty(name: "builtInTransform", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BuiltInTransform
        {
            get
            {
                return null;
            }
        }

        /// <summary>The output stream of the transform. Only required if the data flow changes data to a different stream.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#output_stream MonitorDataCollectionRule#output_stream}
        /// </remarks>
        [JsiiProperty(name: "outputStream", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OutputStream
        {
            get
            {
                return null;
            }
        }

        /// <summary>The KQL query to transform stream data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#transform_kql MonitorDataCollectionRule#transform_kql}
        /// </remarks>
        [JsiiProperty(name: "transformKql", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TransformKql
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDataFlow), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataFlow")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataFlow
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of destination names. An `azure_monitor_metrics` data source only allows for stream of kind `Microsoft-InsightsMetrics`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#destinations MonitorDataCollectionRule#destinations}
            /// </remarks>
            [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Destinations
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>A list of streams.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#streams MonitorDataCollectionRule#streams}
            /// </remarks>
            [JsiiProperty(name: "streams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Streams
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The built-in transform to transform stream data.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#built_in_transform MonitorDataCollectionRule#built_in_transform}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "builtInTransform", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BuiltInTransform
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The output stream of the transform. Only required if the data flow changes data to a different stream.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#output_stream MonitorDataCollectionRule#output_stream}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "outputStream", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OutputStream
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The KQL query to transform stream data.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#transform_kql MonitorDataCollectionRule#transform_kql}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "transformKql", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TransformKql
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
