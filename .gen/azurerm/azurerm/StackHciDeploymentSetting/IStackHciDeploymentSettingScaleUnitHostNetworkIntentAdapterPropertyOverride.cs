using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride")]
    public interface IStackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride
    {
        /// <summary>The jumbo frame size of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#jumbo_packet StackHciDeploymentSetting#jumbo_packet}
        /// </remarks>
        [JsiiProperty(name: "jumboPacket", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? JumboPacket
        {
            get
            {
                return null;
            }
        }

        /// <summary>The network direct of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_direct StackHciDeploymentSetting#network_direct}
        /// </remarks>
        [JsiiProperty(name: "networkDirect", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NetworkDirect
        {
            get
            {
                return null;
            }
        }

        /// <summary>The network direct technology of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_direct_technology StackHciDeploymentSetting#network_direct_technology}
        /// </remarks>
        [JsiiProperty(name: "networkDirectTechnology", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NetworkDirectTechnology
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitHostNetworkIntentAdapterPropertyOverride
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The jumbo frame size of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#jumbo_packet StackHciDeploymentSetting#jumbo_packet}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "jumboPacket", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? JumboPacket
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The network direct of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_direct StackHciDeploymentSetting#network_direct}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "networkDirect", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NetworkDirect
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The network direct technology of the adapter. This parameter should only be modified based on your OEM guidance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_direct_technology StackHciDeploymentSetting#network_direct_technology}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "networkDirectTechnology", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NetworkDirectTechnology
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
