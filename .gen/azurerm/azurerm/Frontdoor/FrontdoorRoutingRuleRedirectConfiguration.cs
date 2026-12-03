using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.frontdoor.FrontdoorRoutingRuleRedirectConfiguration")]
    public class FrontdoorRoutingRuleRedirectConfiguration : azurerm.Frontdoor.IFrontdoorRoutingRuleRedirectConfiguration
    {
        /// <summary>Protocol to use when redirecting.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#redirect_protocol Frontdoor#redirect_protocol}
        /// </remarks>
        [JsiiProperty(name: "redirectProtocol", typeJson: "{\"primitive\":\"string\"}")]
        public string RedirectProtocol
        {
            get;
            set;
        }

        /// <summary>Status code for the redirect.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#redirect_type Frontdoor#redirect_type}
        /// </remarks>
        [JsiiProperty(name: "redirectType", typeJson: "{\"primitive\":\"string\"}")]
        public string RedirectType
        {
            get;
            set;
        }

        /// <summary>The destination fragment in the portion of URL after `#`.</summary>
        /// <remarks>
        /// Set this to add a fragment to the redirect URL.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_fragment Frontdoor#custom_fragment}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customFragment", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomFragment
        {
            get;
            set;
        }

        /// <summary>Set this to change the URL for the redirection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_host Frontdoor#custom_host}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customHost", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomHost
        {
            get;
            set;
        }

        /// <summary>The path to retain as per the incoming request, or update in the URL for the redirection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_path Frontdoor#custom_path}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomPath
        {
            get;
            set;
        }

        /// <summary>Replace any existing query string from the incoming request URL.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_query_string Frontdoor#custom_query_string}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customQueryString", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomQueryString
        {
            get;
            set;
        }
    }
}
