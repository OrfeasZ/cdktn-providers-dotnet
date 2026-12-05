using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.AiSearchInstance
{
    [JsiiByValue(fqn: "cloudflare.aiSearchInstance.AiSearchInstanceSourceParams")]
    public class AiSearchInstanceSourceParams : cloudflare.AiSearchInstance.IAiSearchInstanceSourceParams
    {
        /// <summary>D1 source configuration.</summary>
        /// <remarks>
        /// Required when creating a d1 instance and ignored for other types. For d1, include_items and exclude_items match each row's item key, <c>&lt;id&gt;.md</c>; a submitted source_params replaces both lists (an omitted list is cleared), so omit source_params to keep them.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#d1 AiSearchInstance#d1}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "d1", typeJson: "{\"fqn\":\"cloudflare.aiSearchInstance.AiSearchInstanceSourceParamsD1\"}", isOptional: true)]
        public cloudflare.AiSearchInstance.IAiSearchInstanceSourceParamsD1? D1
        {
            get;
            set;
        }

        /// <summary>List of path patterns to exclude.</summary>
        /// <remarks>
        /// Uses micromatch glob syntax: * matches within a path segment, ** matches across path segments (e.g., /admin/** matches /admin/users and /admin/settings/advanced). Most accounts have a limit of 10 rules; contact support to raise it.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#exclude_items AiSearchInstance#exclude_items}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "excludeItems", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ExcludeItems
        {
            get;
            set;
        }

        /// <summary>List of path patterns to include.</summary>
        /// <remarks>
        /// Uses micromatch glob syntax: * matches within a path segment, ** matches across path segments (e.g., /blog/** matches /blog/post and /blog/2024/post). Most accounts have a limit of 10 rules; contact support to raise it.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#include_items AiSearchInstance#include_items}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "includeItems", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IncludeItems
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#prefix AiSearchInstance#prefix}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "prefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Prefix
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#r2_jurisdiction AiSearchInstance#r2_jurisdiction}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "r2Jurisdiction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? R2Jurisdiction
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#web_crawler AiSearchInstance#web_crawler}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "webCrawler", typeJson: "{\"fqn\":\"cloudflare.aiSearchInstance.AiSearchInstanceSourceParamsWebCrawler\"}", isOptional: true)]
        public cloudflare.AiSearchInstance.IAiSearchInstanceSourceParamsWebCrawler? WebCrawler
        {
            get;
            set;
        }
    }
}
