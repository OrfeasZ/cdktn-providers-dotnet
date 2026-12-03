using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageManagementPolicy
{
    [JsiiInterface(nativeType: typeof(IStorageManagementPolicyRuleFilters), fullyQualifiedName: "azurerm.storageManagementPolicy.StorageManagementPolicyRuleFilters")]
    public interface IStorageManagementPolicyRuleFilters
    {
        /// <summary>An array of predefined values.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#blob_types StorageManagementPolicy#blob_types}
        /// </remarks>
        [JsiiProperty(name: "blobTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] BlobTypes
        {
            get;
        }

        /// <summary>match_blob_index_tag block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#match_blob_index_tag StorageManagementPolicy#match_blob_index_tag}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.StorageManagementPolicy.IStorageManagementPolicyRuleFiltersMatchBlobIndexTag" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "matchBlobIndexTag", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.storageManagementPolicy.StorageManagementPolicyRuleFiltersMatchBlobIndexTag\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? MatchBlobIndexTag
        {
            get
            {
                return null;
            }
        }

        /// <summary>An array of strings for prefixes to be matched.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#prefix_match StorageManagementPolicy#prefix_match}
        /// </remarks>
        [JsiiProperty(name: "prefixMatch", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? PrefixMatch
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageManagementPolicyRuleFilters), fullyQualifiedName: "azurerm.storageManagementPolicy.StorageManagementPolicyRuleFilters")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageManagementPolicy.IStorageManagementPolicyRuleFilters
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>An array of predefined values.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#blob_types StorageManagementPolicy#blob_types}
            /// </remarks>
            [JsiiProperty(name: "blobTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] BlobTypes
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>match_blob_index_tag block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#match_blob_index_tag StorageManagementPolicy#match_blob_index_tag}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.StorageManagementPolicy.IStorageManagementPolicyRuleFiltersMatchBlobIndexTag" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "matchBlobIndexTag", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.storageManagementPolicy.StorageManagementPolicyRuleFiltersMatchBlobIndexTag\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? MatchBlobIndexTag
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>An array of strings for prefixes to be matched.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#prefix_match StorageManagementPolicy#prefix_match}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "prefixMatch", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? PrefixMatch
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
