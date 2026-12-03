using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnEndpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cdnEndpoint.CdnEndpointGeoFilter")]
    public class CdnEndpointGeoFilter : azurerm.CdnEndpoint.ICdnEndpointGeoFilter
    {
        /// <summary>The Action of the Geo Filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#action CdnEndpoint#action}
        /// </remarks>
        [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}")]
        public string Action
        {
            get;
            set;
        }

        /// <summary>A List of two letter country codes (e.g. `US`, `GB`) to be associated with this Geo Filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#country_codes CdnEndpoint#country_codes}
        /// </remarks>
        [JsiiProperty(name: "countryCodes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] CountryCodes
        {
            get;
            set;
        }

        /// <summary>The relative path applicable to geo filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#relative_path CdnEndpoint#relative_path}
        /// </remarks>
        [JsiiProperty(name: "relativePath", typeJson: "{\"primitive\":\"string\"}")]
        public string RelativePath
        {
            get;
            set;
        }
    }
}
