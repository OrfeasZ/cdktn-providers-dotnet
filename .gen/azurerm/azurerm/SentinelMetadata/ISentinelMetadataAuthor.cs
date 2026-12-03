using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SentinelMetadata
{
    [JsiiInterface(nativeType: typeof(ISentinelMetadataAuthor), fullyQualifiedName: "azurerm.sentinelMetadata.SentinelMetadataAuthor")]
    public interface ISentinelMetadataAuthor
    {
        /// <summary>The email address of the author contact.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#email SentinelMetadata#email}
        /// </remarks>
        [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Email
        {
            get
            {
                return null;
            }
        }

        /// <summary>The link for author/vendor page.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#link SentinelMetadata#link}
        /// </remarks>
        [JsiiProperty(name: "link", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Link
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the author, company or person.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#name SentinelMetadata#name}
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

        [JsiiTypeProxy(nativeType: typeof(ISentinelMetadataAuthor), fullyQualifiedName: "azurerm.sentinelMetadata.SentinelMetadataAuthor")]
        internal sealed class _Proxy : DeputyBase, azurerm.SentinelMetadata.ISentinelMetadataAuthor
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The email address of the author contact.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#email SentinelMetadata#email}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Email
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The link for author/vendor page.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#link SentinelMetadata#link}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "link", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Link
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The name of the author, company or person.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/sentinel_metadata#name SentinelMetadata#name}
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
