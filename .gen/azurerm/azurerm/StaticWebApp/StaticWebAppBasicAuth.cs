using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StaticWebApp
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.staticWebApp.StaticWebAppBasicAuth")]
    public class StaticWebAppBasicAuth : azurerm.StaticWebApp.IStaticWebAppBasicAuth
    {
        /// <summary>The Environment types to use the Basic Auth for access.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/static_web_app#environments StaticWebApp#environments}
        /// </remarks>
        [JsiiProperty(name: "environments", typeJson: "{\"primitive\":\"string\"}")]
        public string Environments
        {
            get;
            set;
        }

        /// <summary>The password for the basic authentication access.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/static_web_app#password StaticWebApp#password}
        /// </remarks>
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}")]
        public string Password
        {
            get;
            set;
        }
    }
}
