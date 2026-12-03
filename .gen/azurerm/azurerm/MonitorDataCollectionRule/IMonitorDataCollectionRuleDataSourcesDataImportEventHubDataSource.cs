using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource")]
    public interface IMonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource
    {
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

        /// <summary>The stream to collect from Event Hub.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#stream MonitorDataCollectionRule#stream}
        /// </remarks>
        [JsiiProperty(name: "stream", typeJson: "{\"primitive\":\"string\"}")]
        string Stream
        {
            get;
        }

        /// <summary>The Event Hub consumer group name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#consumer_group MonitorDataCollectionRule#consumer_group}
        /// </remarks>
        [JsiiProperty(name: "consumerGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ConsumerGroup
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDataSourcesDataImportEventHubDataSource
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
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

            /// <summary>The stream to collect from Event Hub.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#stream MonitorDataCollectionRule#stream}
            /// </remarks>
            [JsiiProperty(name: "stream", typeJson: "{\"primitive\":\"string\"}")]
            public string Stream
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Event Hub consumer group name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#consumer_group MonitorDataCollectionRule#consumer_group}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "consumerGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ConsumerGroup
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
