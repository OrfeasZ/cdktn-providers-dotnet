using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource")]
    public class MonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource : azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource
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

        /// <summary>The stream to collect from Event Hub.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#stream MonitorDataCollectionRule#stream}
        /// </remarks>
        [JsiiProperty(name: "stream", typeJson: "{\"primitive\":\"string\"}")]
        public string Stream
        {
            get;
            set;
        }

        /// <summary>The Event Hub consumer group name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#consumer_group MonitorDataCollectionRule#consumer_group}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "consumerGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ConsumerGroup
        {
            get;
            set;
        }
    }
}
