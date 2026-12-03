using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BillingAccountCostManagementExport
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.billingAccountCostManagementExport.BillingAccountCostManagementExportExportDataStorageLocation")]
    public class BillingAccountCostManagementExportExportDataStorageLocation : azurerm.BillingAccountCostManagementExport.IBillingAccountCostManagementExportExportDataStorageLocation
    {
        /// <summary>The Resource Manager ID of the container where exports will be uploaded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/billing_account_cost_management_export#container_id BillingAccountCostManagementExport#container_id}
        /// </remarks>
        [JsiiProperty(name: "containerId", typeJson: "{\"primitive\":\"string\"}")]
        public string ContainerId
        {
            get;
            set;
        }

        /// <summary>The path of the directory where exports will be uploaded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/billing_account_cost_management_export#root_folder_path BillingAccountCostManagementExport#root_folder_path}
        /// </remarks>
        [JsiiProperty(name: "rootFolderPath", typeJson: "{\"primitive\":\"string\"}")]
        public string RootFolderPath
        {
            get;
            set;
        }
    }
}
