using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.AiSearchInstance
{
    [JsiiInterface(nativeType: typeof(IAiSearchInstanceSourceParamsD1), fullyQualifiedName: "cloudflare.aiSearchInstance.AiSearchInstanceSourceParamsD1")]
    public interface IAiSearchInstanceSourceParamsD1
    {
        /// <summary>Read-only SELECT query run against the D1 database.</summary>
        /// <remarks>
        /// It must return an <c>id</c> column that uniquely identifies each row. Columns named <c>title</c> and <c>content</c> set the document title and body, and up to 5 <c>meta_*</c> columns become filterable custom metadata; any other column is indexed as a labelled field. Every sync reads the full result, up to 100,000 rows, with the instance's token, and those reads count against your D1 usage. Leading and trailing whitespace is trimmed before the query is stored.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#query AiSearchInstance#query}
        /// </remarks>
        [JsiiProperty(name: "query", typeJson: "{\"primitive\":\"string\"}")]
        string Query
        {
            get;
        }

        /// <summary>How each row is rendered into the indexed document: labelled renders the title, the labelled fields, then the content;</summary>
        /// <remarks>
        /// content_only renders the title and content (labelled fields only when there is no content); key_value renders every column as name: value; json renders every column as a JSON object.
        /// Available values: "labelled", "content_only", "key_value", "json".
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#template AiSearchInstance#template}
        /// </remarks>
        [JsiiProperty(name: "template", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Template
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAiSearchInstanceSourceParamsD1), fullyQualifiedName: "cloudflare.aiSearchInstance.AiSearchInstanceSourceParamsD1")]
        internal sealed class _Proxy : DeputyBase, cloudflare.AiSearchInstance.IAiSearchInstanceSourceParamsD1
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Read-only SELECT query run against the D1 database.</summary>
            /// <remarks>
            /// It must return an <c>id</c> column that uniquely identifies each row. Columns named <c>title</c> and <c>content</c> set the document title and body, and up to 5 <c>meta_*</c> columns become filterable custom metadata; any other column is indexed as a labelled field. Every sync reads the full result, up to 100,000 rows, with the instance's token, and those reads count against your D1 usage. Leading and trailing whitespace is trimmed before the query is stored.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#query AiSearchInstance#query}
            /// </remarks>
            [JsiiProperty(name: "query", typeJson: "{\"primitive\":\"string\"}")]
            public string Query
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>How each row is rendered into the indexed document: labelled renders the title, the labelled fields, then the content;</summary>
            /// <remarks>
            /// content_only renders the title and content (labelled fields only when there is no content); key_value renders every column as name: value; json renders every column as a JSON object.
            /// Available values: "labelled", "content_only", "key_value", "json".
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/ai_search_instance#template AiSearchInstance#template}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "template", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Template
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
