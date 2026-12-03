using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool")]
    public class StackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool : azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitInfrastructureNetworkIpPool
    {
        /// <summary>The starting IP address for the management network.</summary>
        /// <remarks>
        /// A minimum of six free, contiguous IPv4 addresses (excluding your host IPs) are needed for infrastructure services such as clustering.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#ending_address StackHciDeploymentSetting#ending_address}
        /// </remarks>
        [JsiiProperty(name: "endingAddress", typeJson: "{\"primitive\":\"string\"}")]
        public string EndingAddress
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
