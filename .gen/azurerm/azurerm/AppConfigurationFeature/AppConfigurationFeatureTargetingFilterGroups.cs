using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AppConfigurationFeature
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.appConfigurationFeature.AppConfigurationFeatureTargetingFilterGroups")]
    public class AppConfigurationFeatureTargetingFilterGroups : azurerm.AppConfigurationFeature.IAppConfigurationFeatureTargetingFilterGroups
    {
        /// <summary>The name of the group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_configuration_feature#name AppConfigurationFeature#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>Rollout percentage of the group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_configuration_feature#rollout_percentage AppConfigurationFeature#rollout_percentage}
        /// </remarks>
        [JsiiProperty(name: "rolloutPercentage", typeJson: "{\"primitive\":\"number\"}")]
        public double RolloutPercentage
        {
            get;
            set;
        }
    }
}
