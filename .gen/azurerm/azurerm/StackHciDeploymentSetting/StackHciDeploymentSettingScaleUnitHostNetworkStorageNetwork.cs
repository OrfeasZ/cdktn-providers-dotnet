using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork")]
    public class StackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork : azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitHostNetworkStorageNetwork
    {
        /// <summary>The name of the storage network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The name of the network adapter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#network_adapter_name StackHciDeploymentSetting#network_adapter_name}
        /// </remarks>
        [JsiiProperty(name: "networkAdapterName", typeJson: "{\"primitive\":\"string\"}")]
        public string NetworkAdapterName
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
