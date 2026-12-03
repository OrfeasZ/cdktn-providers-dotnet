using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SubscriptionCostManagementExport
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.subscriptionCostManagementExport.SubscriptionCostManagementExportExportDataOptions")]
    public class SubscriptionCostManagementExportExportDataOptions : azurerm.SubscriptionCostManagementExport.ISubscriptionCostManagementExportExportDataOptions
    {
        /// <summary>The time frame for pulling date for the query. If custom, then a specific time period must be provided.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subscription_cost_management_export#time_frame SubscriptionCostManagementExport#time_frame}
        /// </remarks>
        [JsiiProperty(name: "timeFrame", typeJson: "{\"primitive\":\"string\"}")]
        public string TimeFrame
        {
            get;
            set;
        }

        /// <summary>The type of the query.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subscription_cost_management_export#type SubscriptionCostManagementExport#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
