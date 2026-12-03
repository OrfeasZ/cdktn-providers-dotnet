using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LinuxVirtualMachine
{
    [JsiiInterface(nativeType: typeof(ILinuxVirtualMachineOsImageNotification), fullyQualifiedName: "azurerm.linuxVirtualMachine.LinuxVirtualMachineOsImageNotification")]
    public interface ILinuxVirtualMachineOsImageNotification
    {
        /// <summary>Length of time a notification to be sent to the VM on the instance metadata server till the VM gets OS upgraded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/linux_virtual_machine#timeout LinuxVirtualMachine#timeout}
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

        [JsiiTypeProxy(nativeType: typeof(ILinuxVirtualMachineOsImageNotification), fullyQualifiedName: "azurerm.linuxVirtualMachine.LinuxVirtualMachineOsImageNotification")]
        internal sealed class _Proxy : DeputyBase, azurerm.LinuxVirtualMachine.ILinuxVirtualMachineOsImageNotification
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Length of time a notification to be sent to the VM on the instance metadata server till the VM gets OS upgraded.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/linux_virtual_machine#timeout LinuxVirtualMachine#timeout}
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
