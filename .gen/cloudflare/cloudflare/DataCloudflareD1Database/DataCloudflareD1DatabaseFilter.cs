using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.DataCloudflareD1Database
{
    [JsiiByValue(fqn: "cloudflare.dataCloudflareD1Database.DataCloudflareD1DatabaseFilter")]
    public class DataCloudflareD1DatabaseFilter : cloudflare.DataCloudflareD1Database.IDataCloudflareD1DatabaseFilter
    {
        /// <summary>Comma-separated list of fields to include for each database. When omitted, every field except `recommendation_count` is returned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#fields DataCloudflareD1Database#fields}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Fields
        {
            get;
            set;
        }

        /// <summary>a database name to search for.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#name DataCloudflareD1Database#name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Name
        {
            get;
            set;
        }
    }
}
