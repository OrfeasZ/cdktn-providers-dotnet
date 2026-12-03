using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudService
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.springCloudService.SpringCloudServiceMarketplace")]
    public class SpringCloudServiceMarketplace : azurerm.SpringCloudService.ISpringCloudServiceMarketplace
    {
        /// <summary>The plan ID of the 3rd Party Artifact that is being procured.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#plan SpringCloudService#plan}
        /// </remarks>
        [JsiiProperty(name: "plan", typeJson: "{\"primitive\":\"string\"}")]
        public string Plan
        {
            get;
            set;
        }

        /// <summary>The 3rd Party artifact that is being procured.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#product SpringCloudService#product}
        /// </remarks>
        [JsiiProperty(name: "product", typeJson: "{\"primitive\":\"string\"}")]
        public string Product
        {
            get;
            set;
        }

        /// <summary>The publisher ID of the 3rd Party Artifact that is being procured.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#publisher SpringCloudService#publisher}
        /// </remarks>
        [JsiiProperty(name: "publisher", typeJson: "{\"primitive\":\"string\"}")]
        public string Publisher
        {
            get;
            set;
        }
    }
}
