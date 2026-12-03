using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    [JsiiInterface(nativeType: typeof(IMonitorDataCollectionRuleDestinationsEventHubDirect), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDestinationsEventHubDirect")]
    public interface IMonitorDataCollectionRuleDestinationsEventHubDirect
    {
        /// <summary>The resource ID of the Event Hub.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#event_hub_id MonitorDataCollectionRule#event_hub_id}
        /// </remarks>
        [JsiiProperty(name: "eventHubId", typeJson: "{\"primitive\":\"string\"}")]
        string EventHubId
        {
            get;
        }

        /// <summary>The name which should be used for this destination.</summary>
        /// <remarks>
        /// This name should be unique across all destinations regardless of type within the Data Collection Rule.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#name MonitorDataCollectionRule#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorDataCollectionRuleDestinationsEventHubDirect), fullyQualifiedName: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDestinationsEventHubDirect")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDestinationsEventHubDirect
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The resource ID of the Event Hub.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#event_hub_id MonitorDataCollectionRule#event_hub_id}
            /// </remarks>
            [JsiiProperty(name: "eventHubId", typeJson: "{\"primitive\":\"string\"}")]
            public string EventHubId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name which should be used for this destination.</summary>
            /// <remarks>
            /// This name should be unique across all destinations regardless of type within the Data Collection Rule.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#name MonitorDataCollectionRule#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
