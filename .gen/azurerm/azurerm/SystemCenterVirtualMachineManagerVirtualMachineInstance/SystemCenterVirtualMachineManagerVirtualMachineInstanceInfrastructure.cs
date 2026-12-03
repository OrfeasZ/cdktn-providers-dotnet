using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SystemCenterVirtualMachineManagerVirtualMachineInstance
{
    [JsiiByValue(fqn: "azurerm.systemCenterVirtualMachineManagerVirtualMachineInstance.SystemCenterVirtualMachineManagerVirtualMachineInstanceInfrastructure")]
    public class SystemCenterVirtualMachineManagerVirtualMachineInstanceInfrastructure : azurerm.SystemCenterVirtualMachineManagerVirtualMachineInstance.ISystemCenterVirtualMachineManagerVirtualMachineInstanceInfrastructure
    {
        /// <summary>The type of checkpoint supported for the Virtual Machine.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/system_center_virtual_machine_manager_virtual_machine_instance#checkpoint_type SystemCenterVirtualMachineManagerVirtualMachineInstance#checkpoint_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "checkpointType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CheckpointType
        {
            get;
            set;
        }

        /// <summary>The ID of the System Center Virtual Machine Manager Cloud resource to use for deploying the Virtual Machine.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/system_center_virtual_machine_manager_virtual_machine_instance#system_center_virtual_machine_manager_cloud_id SystemCenterVirtualMachineManagerVirtualMachineInstance#system_center_virtual_machine_manager_cloud_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemCenterVirtualMachineManagerCloudId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SystemCenterVirtualMachineManagerCloudId
        {
            get;
            set;
        }

        /// <summary>The ID of the System Center Virtual Machine Manager Inventory Item for System Center Virtual Machine Manager Virtual Machine Instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/system_center_virtual_machine_manager_virtual_machine_instance#system_center_virtual_machine_manager_inventory_item_id SystemCenterVirtualMachineManagerVirtualMachineInstance#system_center_virtual_machine_manager_inventory_item_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemCenterVirtualMachineManagerInventoryItemId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SystemCenterVirtualMachineManagerInventoryItemId
        {
            get;
            set;
        }

        /// <summary>The ID of the System Center Virtual Machine Manager Virtual Machine Template to use for deploying the Virtual Machine.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/system_center_virtual_machine_manager_virtual_machine_instance#system_center_virtual_machine_manager_template_id SystemCenterVirtualMachineManagerVirtualMachineInstance#system_center_virtual_machine_manager_template_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemCenterVirtualMachineManagerTemplateId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SystemCenterVirtualMachineManagerTemplateId
        {
            get;
            set;
        }

        /// <summary>The ID of the System Center Virtual Machine Manager Virtual Machine.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/system_center_virtual_machine_manager_virtual_machine_instance#system_center_virtual_machine_manager_virtual_machine_server_id SystemCenterVirtualMachineManagerVirtualMachineInstance#system_center_virtual_machine_manager_virtual_machine_server_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemCenterVirtualMachineManagerVirtualMachineServerId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SystemCenterVirtualMachineManagerVirtualMachineServerId
        {
            get;
            set;
        }
    }
}
