using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WindowsVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IWindowsVirtualMachineOsImageNotification), fullyQualifiedName: "azurerm.windowsVirtualMachine.WindowsVirtualMachineOsImageNotification")]
    public interface IWindowsVirtualMachineOsImageNotification
    {
        /// <summary>Length of time a notification to be sent to the VM on the instance metadata server till the VM gets OS upgraded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#timeout WindowsVirtualMachine#timeout}
        /// </remarks>
        [JsiiProperty(name: "timeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Timeout
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IWindowsVirtualMachineOsImageNotification), fullyQualifiedName: "azurerm.windowsVirtualMachine.WindowsVirtualMachineOsImageNotification")]
        internal sealed class _Proxy : DeputyBase, azurerm.WindowsVirtualMachine.IWindowsVirtualMachineOsImageNotification
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Length of time a notification to be sent to the VM on the instance metadata server till the VM gets OS upgraded.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#timeout WindowsVirtualMachine#timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Timeout
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
