using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiInterface(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride")]
    public interface IStackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride
    {
        /// <summary>The IoV enable status for Virtual Switch.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#enable_iov StackHciDeploymentSetting#enable_iov}
        /// </remarks>
        [JsiiProperty(name: "enableIov", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EnableIov
        {
            get
            {
                return null;
            }
        }

        /// <summary>The load balancing algorithm for Virtual Switch.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#load_balancing_algorithm StackHciDeploymentSetting#load_balancing_algorithm}
        /// </remarks>
        [JsiiProperty(name: "loadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? LoadBalancingAlgorithm
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride), fullyQualifiedName: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride")]
        internal sealed class _Proxy : DeputyBase, azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitHostNetworkIntentVirtualSwitchConfigurationOverride
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The IoV enable status for Virtual Switch.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#enable_iov StackHciDeploymentSetting#enable_iov}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "enableIov", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EnableIov
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The load balancing algorithm for Virtual Switch.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#load_balancing_algorithm StackHciDeploymentSetting#load_balancing_algorithm}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "loadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? LoadBalancingAlgorithm
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
