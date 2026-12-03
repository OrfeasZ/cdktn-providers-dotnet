using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DevTestWindowsVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IDevTestWindowsVirtualMachineInboundNatRule), fullyQualifiedName: "azurerm.devTestWindowsVirtualMachine.DevTestWindowsVirtualMachineInboundNatRule")]
    public interface IDevTestWindowsVirtualMachineInboundNatRule
    {
        /// <summary>The Backend Port associated with this NAT Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_windows_virtual_machine#backend_port DevTestWindowsVirtualMachine#backend_port}
        /// </remarks>
        [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
        double BackendPort
        {
            get;
        }

        /// <summary>The Protocol used for this NAT Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_windows_virtual_machine#protocol DevTestWindowsVirtualMachine#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        string Protocol
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDevTestWindowsVirtualMachineInboundNatRule), fullyQualifiedName: "azurerm.devTestWindowsVirtualMachine.DevTestWindowsVirtualMachineInboundNatRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.DevTestWindowsVirtualMachine.IDevTestWindowsVirtualMachineInboundNatRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Backend Port associated with this NAT Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_windows_virtual_machine#backend_port DevTestWindowsVirtualMachine#backend_port}
            /// </remarks>
            [JsiiProperty(name: "backendPort", typeJson: "{\"primitive\":\"number\"}")]
            public double BackendPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The Protocol used for this NAT Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_test_windows_virtual_machine#protocol DevTestWindowsVirtualMachine#protocol}
            /// </remarks>
            [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
            public string Protocol
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
