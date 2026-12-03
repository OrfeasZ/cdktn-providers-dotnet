using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineScaleSet
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig")]
    public interface IVirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig
    {
        /// <summary>The name of the component to configure with the added content. The only allowable value is `Microsoft-Windows-Shell-Setup`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#component VirtualMachineScaleSet#component}
        /// </remarks>
        [JsiiProperty(name: "component", typeJson: "{\"primitive\":\"string\"}")]
        string Component
        {
            get;
        }

        /// <summary>The base-64 encoded XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#content VirtualMachineScaleSet#content}
        /// </remarks>
        [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
        string Content
        {
            get;
        }

        /// <summary>The name of the pass that the content applies to. The only allowable value is `oobeSystem`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#pass VirtualMachineScaleSet#pass}
        /// </remarks>
        [JsiiProperty(name: "pass", typeJson: "{\"primitive\":\"string\"}")]
        string Pass
        {
            get;
        }

        /// <summary>The name of the setting to which the content applies.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#setting_name VirtualMachineScaleSet#setting_name}
        /// </remarks>
        [JsiiProperty(name: "settingName", typeJson: "{\"primitive\":\"string\"}")]
        string SettingName
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachineScaleSet.IVirtualMachineScaleSetOsProfileWindowsConfigAdditionalUnattendConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the component to configure with the added content. The only allowable value is `Microsoft-Windows-Shell-Setup`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#component VirtualMachineScaleSet#component}
            /// </remarks>
            [JsiiProperty(name: "component", typeJson: "{\"primitive\":\"string\"}")]
            public string Component
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The base-64 encoded XML formatted content that is added to the unattend.xml file for the specified path and component.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#content VirtualMachineScaleSet#content}
            /// </remarks>
            [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
            public string Content
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the pass that the content applies to. The only allowable value is `oobeSystem`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#pass VirtualMachineScaleSet#pass}
            /// </remarks>
            [JsiiProperty(name: "pass", typeJson: "{\"primitive\":\"string\"}")]
            public string Pass
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the setting to which the content applies.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#setting_name VirtualMachineScaleSet#setting_name}
            /// </remarks>
            [JsiiProperty(name: "settingName", typeJson: "{\"primitive\":\"string\"}")]
            public string SettingName
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
