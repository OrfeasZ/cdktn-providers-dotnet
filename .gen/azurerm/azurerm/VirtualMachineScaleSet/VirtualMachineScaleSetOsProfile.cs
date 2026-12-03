using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineScaleSet
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetOsProfile")]
    public class VirtualMachineScaleSetOsProfile : azurerm.VirtualMachineScaleSet.IVirtualMachineScaleSetOsProfile
    {
        /// <summary>The administrator account name to use for all the instances of Virtual Machines in the scale set.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#admin_username VirtualMachineScaleSet#admin_username}
        /// </remarks>
        [JsiiProperty(name: "adminUsername", typeJson: "{\"primitive\":\"string\"}")]
        public string AdminUsername
        {
            get;
            set;
        }

        /// <summary>The computer name prefix for all of the Virtual Machines in the scale set.</summary>
        /// <remarks>
        /// Computer name prefixes must be 1 to 9 characters long for windows images and 1 - 58 for Linux.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#computer_name_prefix VirtualMachineScaleSet#computer_name_prefix}
        /// </remarks>
        [JsiiProperty(name: "computerNamePrefix", typeJson: "{\"primitive\":\"string\"}")]
        public string ComputerNamePrefix
        {
            get;
            set;
        }

        /// <summary>The administrator password to use for all the instances of Virtual Machines in a scale set.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#admin_password VirtualMachineScaleSet#admin_password}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "adminPassword", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AdminPassword
        {
            get;
            set;
        }

        /// <summary>The custom data to supply to the machine.</summary>
        /// <remarks>
        /// On Linux-based systems, this can be used as a cloud-init script. On other systems, this will be copied as a file on disk. Internally, Terraform will base64 encode this value before sending it to the API. The maximum length of the binary array is 65535 bytes.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#custom_data VirtualMachineScaleSet#custom_data}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customData", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomData
        {
            get;
            set;
        }
    }
}
