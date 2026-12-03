using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorDataCollectionRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorDataCollectionRule.MonitorDataCollectionRuleDestinationsMonitorAccount")]
    public class MonitorDataCollectionRuleDestinationsMonitorAccount : azurerm.MonitorDataCollectionRule.IMonitorDataCollectionRuleDestinationsMonitorAccount
    {
        /// <summary>The resource ID of the Monitor Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_data_collection_rule#monitor_account_id MonitorDataCollectionRule#monitor_account_id}
        /// </remarks>
        [JsiiProperty(name: "monitorAccountId", typeJson: "{\"primitive\":\"string\"}")]
        public string MonitorAccountId
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
