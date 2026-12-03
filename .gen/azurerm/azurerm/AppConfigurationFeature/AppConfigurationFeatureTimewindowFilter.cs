using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AppConfigurationFeature
{
    [JsiiByValue(fqn: "azurerm.appConfigurationFeature.AppConfigurationFeatureTimewindowFilter")]
    public class AppConfigurationFeatureTimewindowFilter : azurerm.AppConfigurationFeature.IAppConfigurationFeatureTimewindowFilter
    {
        /// <summary>The latest timestamp the feature is enabled. The timestamp must be in RFC3339 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_configuration_feature#end AppConfigurationFeature#end}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "end", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? End
        {
            get;
            set;
        }

        /// <summary>The earliest timestamp the feature is enabled. The timestamp must be in RFC3339 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_configuration_feature#start AppConfigurationFeature#start}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Start
        {
            get;
            set;
        }
    }
}
