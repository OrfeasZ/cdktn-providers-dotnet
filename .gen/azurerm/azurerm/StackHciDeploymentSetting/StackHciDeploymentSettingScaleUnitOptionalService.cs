using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciDeploymentSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.stackHciDeploymentSetting.StackHciDeploymentSettingScaleUnitOptionalService")]
    public class StackHciDeploymentSettingScaleUnitOptionalService : azurerm.StackHciDeploymentSetting.IStackHciDeploymentSettingScaleUnitOptionalService
    {
        /// <summary>The name of custom location. A custom location will be created after the deployment is completed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_deployment_setting#custom_location StackHciDeploymentSetting#custom_location}
        /// </remarks>
        [JsiiProperty(name: "customLocation", typeJson: "{\"primitive\":\"string\"}")]
        public string CustomLocation
        {
            get;
            set;
        }
    }
}
