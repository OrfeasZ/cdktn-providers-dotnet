using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourceGroupCostManagementExport
{
    [JsiiInterface(nativeType: typeof(IResourceGroupCostManagementExportExportDataStorageLocation), fullyQualifiedName: "azurerm.resourceGroupCostManagementExport.ResourceGroupCostManagementExportExportDataStorageLocation")]
    public interface IResourceGroupCostManagementExportExportDataStorageLocation
    {
        /// <summary>The Resource Manager ID of the container where exports will be uploaded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#container_id ResourceGroupCostManagementExport#container_id}
        /// </remarks>
        [JsiiProperty(name: "containerId", typeJson: "{\"primitive\":\"string\"}")]
        string ContainerId
        {
            get;
        }

        /// <summary>The path of the directory where exports will be uploaded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#root_folder_path ResourceGroupCostManagementExport#root_folder_path}
        /// </remarks>
        [JsiiProperty(name: "rootFolderPath", typeJson: "{\"primitive\":\"string\"}")]
        string RootFolderPath
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IResourceGroupCostManagementExportExportDataStorageLocation), fullyQualifiedName: "azurerm.resourceGroupCostManagementExport.ResourceGroupCostManagementExportExportDataStorageLocation")]
        internal sealed class _Proxy : DeputyBase, azurerm.ResourceGroupCostManagementExport.IResourceGroupCostManagementExportExportDataStorageLocation
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Resource Manager ID of the container where exports will be uploaded.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#container_id ResourceGroupCostManagementExport#container_id}
            /// </remarks>
            [JsiiProperty(name: "containerId", typeJson: "{\"primitive\":\"string\"}")]
            public string ContainerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The path of the directory where exports will be uploaded.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_group_cost_management_export#root_folder_path ResourceGroupCostManagementExport#root_folder_path}
            /// </remarks>
            [JsiiProperty(name: "rootFolderPath", typeJson: "{\"primitive\":\"string\"}")]
            public string RootFolderPath
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
