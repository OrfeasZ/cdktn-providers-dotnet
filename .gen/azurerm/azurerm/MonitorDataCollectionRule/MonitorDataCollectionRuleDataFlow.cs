using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataFlow")]
    public class MonitorDataCollectionRuleDataFlow : azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataFlow
    {
        /// <summary>A list of destination names. An `azure_monitor_metrics` data source only allows for stream of kind `Microsoft-InsightsMetrics`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#destinations MonitorDataCollectionRule#destinations}
        /// </remarks>
        [JsiiProperty(name: "destinations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Destinations
        {
            get;
            set;
        }

        /// <summary>A list of streams.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#streams MonitorDataCollectionRule#streams}
        /// </remarks>
        [JsiiProperty(name: "streams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Streams
        {
            get;
            set;
        }

        /// <summary>The built-in transform to transform stream data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#built_in_transform MonitorDataCollectionRule#built_in_transform}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "builtInTransform", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BuiltInTransform
        {
            get;
            set;
        }

        /// <summary>The output stream of the transform. Only required if the data flow changes data to a different stream.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#output_stream MonitorDataCollectionRule#output_stream}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "outputStream", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? OutputStream
        {
            get;
            set;
        }

        /// <summary>The KQL query to transform stream data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#transform_kql MonitorDataCollectionRule#transform_kql}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "transformKql", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TransformKql
        {
            get;
            set;
        }
    }
}
