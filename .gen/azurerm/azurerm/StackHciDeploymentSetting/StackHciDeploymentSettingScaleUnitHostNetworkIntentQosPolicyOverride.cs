using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    [JsiiByValue(fqn: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitHostNetworkIntentQosPolicyOverride")]
    public class StackHciDeploymentSettingScaleUnitHostNetworkIntentQosPolicyOverride : azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitHostNetworkIntentQosPolicyOverride
    {
        /// <summary>The percentage of the allocated storage traffic bandwidth. This parameter should only be modified based on your OEM guidance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#bandwidth_percentage_smb StackHciDeploymentSetting#bandwidth_percentage_smb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "bandwidthPercentageSmb", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BandwidthPercentageSmb
        {
            get;
            set;
        }

        /// <summary>The Cluster traffic priority. This parameter should only be modified based on your OEM guidance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#priority_value8021_action_cluster StackHciDeploymentSetting#priority_value8021_action_cluster}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "priorityValue8021ActionCluster", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PriorityValue8021ActionCluster
        {
            get;
            set;
        }

        /// <summary>The Priority Flow Control where Data Center Bridging (DCB) is used.</summary>
        /// <remarks>
        /// This parameter should only be modified based on your OEM guidance.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#priority_value8021_action_smb StackHciDeploymentSetting#priority_value8021_action_smb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "priorityValue8021ActionSmb", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PriorityValue8021ActionSmb
        {
            get;
            set;
        }
    }
}
