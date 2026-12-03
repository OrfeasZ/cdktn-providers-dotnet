using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitPhysicalNode), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitPhysicalNode")]
    public interface IStackHciDeploymentSettingScaleUnitPhysicalNode
    {
        /// <summary>The IPv4 address assigned to each physical server on your Azure Stack HCI cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#ipv4_address StackHciDeploymentSetting#ipv4_address}
        /// </remarks>
        [JsiiProperty(name: "ipv4Address", typeJson: "{\"primitive\":\"string\"}")]
        string Ipv4Address
        {
            get;
        }

        /// <summary>The NETBIOS name of each physical server on your Azure Stack HCI cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitPhysicalNode), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitPhysicalNode")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitPhysicalNode
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The IPv4 address assigned to each physical server on your Azure Stack HCI cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#ipv4_address StackHciDeploymentSetting#ipv4_address}
            /// </remarks>
            [JsiiProperty(name: "ipv4Address", typeJson: "{\"primitive\":\"string\"}")]
            public string Ipv4Address
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The NETBIOS name of each physical server on your Azure Stack HCI cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#name StackHciDeploymentSetting#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
