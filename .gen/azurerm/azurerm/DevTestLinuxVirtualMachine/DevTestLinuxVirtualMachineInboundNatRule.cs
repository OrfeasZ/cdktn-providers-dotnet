using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DevTestLinuxVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.devTestLinuxVirtualMachine.DevTestLinuxVirtualMachineInboundNatRule")]
    public class DevTestLinuxVirtualMachineInboundNatRule : azurerm.DevTestLinuxVirtualMachine.IDevTestLinuxVirtualMachineInboundNatRule
    {
        /// <summary>The Backend Port associated with this NAT Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_linux_virtual_machine#backend_port DevTestLinuxVirtualMachine#backend_port}
        /// </remarks>
        [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
        public double BackendPort
        {
            get;
            set;
        }

        /// <summary>The Protocol used for this NAT Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_linux_virtual_machine#protocol DevTestLinuxVirtualMachine#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }
    }
}
