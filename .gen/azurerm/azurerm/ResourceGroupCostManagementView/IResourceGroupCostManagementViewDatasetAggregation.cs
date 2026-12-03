using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourceGroupCostManagementView
{
    [JsiiInterface(nativeType: typeof(IResourceGroupCostManagementViewDatasetAggregation), fullyQualifiedName: "azurerm.resourceGroupCostManagementView.ResourceGroupCostManagementViewDatasetAggregation")]
    public interface IResourceGroupCostManagementViewDatasetAggregation
    {
        /// <summary>The name of the column to aggregate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_view#column_name ResourceGroupCostManagementView#column_name}
        /// </remarks>
        [JsiiProperty(name: "columnName", typeJson: "{\"primitive\":\"string\"}")]
        string ColumnName
        {
            get;
        }

        /// <summary>The name which should be used for this aggregation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_view#name ResourceGroupCostManagementView#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IResourceGroupCostManagementViewDatasetAggregation), fullyQualifiedName: "azurerm.resourceGroupCostManagementView.ResourceGroupCostManagementViewDatasetAggregation")]
        internal sealed class _Proxy : DeputyBase, azurerm.ResourceGroupCostManagementView.IResourceGroupCostManagementViewDatasetAggregation
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the column to aggregate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_view#column_name ResourceGroupCostManagementView#column_name}
            /// </remarks>
            [JsiiProperty(name: "columnName", typeJson: "{\"primitive\":\"string\"}")]
            public string ColumnName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name which should be used for this aggregation.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_view#name ResourceGroupCostManagementView#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
