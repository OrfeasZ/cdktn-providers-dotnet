using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourceGroupCostManagementExport
{
    [JsiiInterface(nativeType: typeof(IResourceGroupCostManagementExportExportDataOptions), fullyQualifiedName: "azurerm.resourceGroupCostManagementExport.ResourceGroupCostManagementExportExportDataOptions")]
    public interface IResourceGroupCostManagementExportExportDataOptions
    {
        /// <summary>The time frame for pulling date for the query. If custom, then a specific time period must be provided.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#time_frame ResourceGroupCostManagementExport#time_frame}
        /// </remarks>
        [JsiiProperty(name: "timeFrame", typeJson: "{\"primitive\":\"string\"}")]
        string TimeFrame
        {
            get;
        }

        /// <summary>The type of the query.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#type ResourceGroupCostManagementExport#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IResourceGroupCostManagementExportExportDataOptions), fullyQualifiedName: "azurerm.resourceGroupCostManagementExport.ResourceGroupCostManagementExportExportDataOptions")]
        internal sealed class _Proxy : DeputyBase, azurerm.ResourceGroupCostManagementExport.IResourceGroupCostManagementExportExportDataOptions
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The time frame for pulling date for the query. If custom, then a specific time period must be provided.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#time_frame ResourceGroupCostManagementExport#time_frame}
            /// </remarks>
            [JsiiProperty(name: "timeFrame", typeJson: "{\"primitive\":\"string\"}")]
            public string TimeFrame
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of the query.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#type ResourceGroupCostManagementExport#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
