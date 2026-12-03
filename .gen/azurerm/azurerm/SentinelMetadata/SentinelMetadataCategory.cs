using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SentinelMetadata
{
    [JsiiByValue(fqn: "azurerm.sentinelMetadata.SentinelMetadataCategory")]
    public class SentinelMetadataCategory : azurerm.SentinelMetadata.ISentinelMetadataCategory
    {
        /// <summary>A list of domains for the solution content item.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#domains SentinelMetadata#domains}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "domains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Domains
        {
            get;
            set;
        }

        /// <summary>A list of industry verticals for the solution content item.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#verticals SentinelMetadata#verticals}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "verticals", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Verticals
        {
            get;
            set;
        }
    }
}
