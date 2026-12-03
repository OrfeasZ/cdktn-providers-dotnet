using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineRunCommand
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachineRunCommand.VirtualMachineRunCommandProtectedParameter")]
    public class VirtualMachineRunCommandProtectedParameter : azurerm.VirtualMachineRunCommand.IVirtualMachineRunCommandProtectedParameter
    {
        /// <summary>The run parameter name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_run_command#name VirtualMachineRunCommand#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The run parameter value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_run_command#value VirtualMachineRunCommand#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        public string Value
        {
            get;
            set;
        }
    }
}
