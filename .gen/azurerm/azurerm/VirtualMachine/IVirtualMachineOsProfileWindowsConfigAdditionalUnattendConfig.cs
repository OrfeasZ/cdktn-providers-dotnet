using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig")]
    public interface IVirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig
    {
        /// <summary>The name of the component to configure with the added content. The only allowable value is `Microsoft-Windows-Shell-Setup`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#component VirtualMachine#component}
        /// </remarks>
        [JsiiProperty(name: "component", typeJson: "{\"primitive\":\"string\"}")]
        string Component
        {
            get;
        }

        /// <summary>The base-64 encoded XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#content VirtualMachine#content}
        /// </remarks>
        [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
        string Content
        {
            get;
        }

        /// <summary>The name of the pass that the content applies to. The only allowable value is `oobeSystem`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#pass VirtualMachine#pass}
        /// </remarks>
        [JsiiProperty(name: "pass", typeJson: "{\"primitive\":\"string\"}")]
        string Pass
        {
            get;
        }

        /// <summary>The name of the setting to which the content applies.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#setting_name VirtualMachine#setting_name}
        /// </remarks>
        [JsiiProperty(name: "settingName", typeJson: "{\"primitive\":\"string\"}")]
        string SettingName
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachine.IVirtualMachineOsProfileWindowsConfigAdditionalUnattendConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the component to configure with the added content. The only allowable value is `Microsoft-Windows-Shell-Setup`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#component VirtualMachine#component}
            /// </remarks>
            [JsiiProperty(name: "component", typeJson: "{\"primitive\":\"string\"}")]
            public string Component
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The base-64 encoded XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#content VirtualMachine#content}
            /// </remarks>
            [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
            public string Content
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the pass that the content applies to. The only allowable value is `oobeSystem`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#pass VirtualMachine#pass}
            /// </remarks>
            [JsiiProperty(name: "pass", typeJson: "{\"primitive\":\"string\"}")]
            public string Pass
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the setting to which the content applies.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#setting_name VirtualMachine#setting_name}
            /// </remarks>
            [JsiiProperty(name: "settingName", typeJson: "{\"primitive\":\"string\"}")]
            public string SettingName
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
