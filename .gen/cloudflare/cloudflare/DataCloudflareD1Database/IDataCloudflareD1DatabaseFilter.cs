using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.DataCloudflareD1Database
{
    [JsiiInterface(nativeType: typeof(IDataCloudflareD1DatabaseFilter), fullyQualifiedName: "cloudflare.dataCloudflareD1Database.DataCloudflareD1DatabaseFilter")]
    public interface IDataCloudflareD1DatabaseFilter
    {
        /// <summary>Comma-separated list of fields to include for each database. When omitted, every field except `recommendation_count` is returned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#fields DataCloudflareD1Database#fields}
        /// </remarks>
        [JsiiProperty(name: "fields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Fields
        {
            get
            {
                return null;
            }
        }

        /// <summary>a database name to search for.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#name DataCloudflareD1Database#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataCloudflareD1DatabaseFilter), fullyQualifiedName: "cloudflare.dataCloudflareD1Database.DataCloudflareD1DatabaseFilter")]
        internal sealed class _Proxy : DeputyBase, cloudflare.DataCloudflareD1Database.IDataCloudflareD1DatabaseFilter
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Comma-separated list of fields to include for each database. When omitted, every field except `recommendation_count` is returned.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#fields DataCloudflareD1Database#fields}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Fields
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>a database name to search for.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/data-sources/d1_database#name DataCloudflareD1Database#name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
