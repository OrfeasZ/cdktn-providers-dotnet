using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachine.VirtualMachineOsProfile")]
    public class VirtualMachineOsProfile : azurerm.VirtualMachine.IVirtualMachineOsProfile
    {
        /// <summary>The name of the local administrator account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#admin_username VirtualMachine#admin_username}
        /// </remarks>
        [JsiiProperty(name: "adminUsername", typeJson: "{\"primitive\":\"string\"}")]
        public string AdminUsername
        {
            get;
            set;
        }

        /// <summary>The name of the Virtual Machine.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#computer_name VirtualMachine#computer_name}
        /// </remarks>
        [JsiiProperty(name: "computerName", typeJson: "{\"primitive\":\"string\"}")]
        public string ComputerName
        {
            get;
            set;
        }

        /// <summary>(Optional for Windows, Optional for Linux) The password associated with the local administrator account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#admin_password VirtualMachine#admin_password}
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
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#custom_data VirtualMachine#custom_data}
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
