using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesIisLog")]
    public class MonitorDataCollectionRuleDataSourcesIisLog : azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesIisLog
    {
        /// <summary>The name which should be used for this data source.</summary>
        /// <remarks>
        /// This name should be unique across all data sources regardless of type within the Data Collection Rule.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#name MonitorDataCollectionRule#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>A list of absolute paths where the log files are located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#log_directories MonitorDataCollectionRule#log_directories}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logDirectories", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? LogDirectories
        {
            get;
            set;
        }
    }
}
