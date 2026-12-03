using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool")]
    public interface IStackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool
    {
        /// <summary>The starting IP address for the management network.</summary>
        /// <remarks>
        /// A minimum of six free, contiguous IPv4 addresses (excluding your host IPs) are needed for infrastructure services such as clustering.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#ending_address StackHciDeploymentSetting#ending_address}
        /// </remarks>
        [JsiiProperty(name: "endingAddress", typeJson: "{\"primitive\":\"string\"}")]
        string EndingAddress
        {
            get;
        }

        /// <summary>The ending IP address for the management network.</summary>
        /// <remarks>
        /// A minimum of six free, contiguous IPv4 addresses (excluding your host IPs) are needed for infrastructure services such as clustering.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#starting_address StackHciDeploymentSetting#starting_address}
        /// </remarks>
        [JsiiProperty(name: "startingAddress", typeJson: "{\"primitive\":\"string\"}")]
        string StartingAddress
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The starting IP address for the management network.</summary>
            /// <remarks>
            /// A minimum of six free, contiguous IPv4 addresses (excluding your host IPs) are needed for infrastructure services such as clustering.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#ending_address StackHciDeploymentSetting#ending_address}
            /// </remarks>
            [JsiiProperty(name: "endingAddress", typeJson: "{\"primitive\":\"string\"}")]
            public string EndingAddress
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ending IP address for the management network.</summary>
            /// <remarks>
            /// A minimum of six free, contiguous IPv4 addresses (excluding your host IPs) are needed for infrastructure services such as clustering.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#starting_address StackHciDeploymentSetting#starting_address}
            /// </remarks>
            [JsiiProperty(name: "startingAddress", typeJson: "{\"primitive\":\"string\"}")]
            public string StartingAddress
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
