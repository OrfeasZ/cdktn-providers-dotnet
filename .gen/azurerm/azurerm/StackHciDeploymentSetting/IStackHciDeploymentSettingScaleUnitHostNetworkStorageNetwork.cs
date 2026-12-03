using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork")]
    public interface IStackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork
    {
        /// <summary>The name of the storage network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The name of the network adapter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_adapter_name StackHciDeploymentSetting#network_adapter_name}
        /// </remarks>
        [JsiiProperty(name: "networkAdapterName", typeJson: "{\"primitive\":\"string\"}")]
        string NetworkAdapterName
        {
            get;
        }

        /// <summary>The ID for the VLAN storage network.</summary>
        /// <remarks>
        /// This setting is applied to the network interfaces that route the storage and VM migration traffic.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#vlan_id StackHciDeploymentSetting#vlan_id}
        /// </remarks>
        [JsiiProperty(name: "vlanId", typeJson: "{\"primitive\":\"string\"}")]
        string VlanId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the storage network.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the network adapter.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_adapter_name StackHciDeploymentSetting#network_adapter_name}
            /// </remarks>
            [JsiiProperty(name: "networkAdapterName", typeJson: "{\"primitive\":\"string\"}")]
            public string NetworkAdapterName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID for the VLAN storage network.</summary>
            /// <remarks>
            /// This setting is applied to the network interfaces that route the storage and VM migration traffic.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#vlan_id StackHciDeploymentSetting#vlan_id}
            /// </remarks>
            [JsiiProperty(name: "vlanId", typeJson: "{\"primitive\":\"string\"}")]
            public string VlanId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
