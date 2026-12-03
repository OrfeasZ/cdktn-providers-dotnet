using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WindowsVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IWindowsVirtualMachineAdditionalUnattendContent), fullyQualifiedName: "azurerm.windowsVirtualMachine.WindowsVirtualMachineAdditionalUnattendContent")]
    public interface IWindowsVirtualMachineAdditionalUnattendContent
    {
        /// <summary>The XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#content WindowsVirtualMachine#content}
        /// </remarks>
        [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
        string Content
        {
            get;
        }

        /// <summary>The name of the setting to which the content applies.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#setting WindowsVirtualMachine#setting}
        /// </remarks>
        [JsiiProperty(name: "setting", typeJson: "{\"primitive\":\"string\"}")]
        string Setting
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IWindowsVirtualMachineAdditionalUnattendContent), fullyQualifiedName: "azurerm.windowsVirtualMachine.WindowsVirtualMachineAdditionalUnattendContent")]
        internal sealed class _Proxy : DeputyBase, azurerm.WindowsVirtualMachine.IWindowsVirtualMachineAdditionalUnattendContent
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#content WindowsVirtualMachine#content}
            /// </remarks>
            [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
            public string Content
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the setting to which the content applies.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/windows_virtual_machine#setting WindowsVirtualMachine#setting}
            /// </remarks>
            [JsiiProperty(name: "setting", typeJson: "{\"primitive\":\"string\"}")]
            public string Setting
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
