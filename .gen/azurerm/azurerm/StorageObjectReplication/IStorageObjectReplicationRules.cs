using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageObjectReplication
{
    [JsiiInterface(nativeType: typeof(IStorageObjectReplicationRules), fullyQualifiedName: "azurerm.storageObjectReplication.StorageObjectReplicationRules")]
    public interface IStorageObjectReplicationRules
    {
        /// <summary>The destination Storage Container name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#destination_container_name StorageObjectReplication#destination_container_name}
        /// </remarks>
        [JsiiProperty(name: "destinationContainerName", typeJson: "{\"primitive\":\"string\"}")]
        string DestinationContainerName
        {
            get;
        }

        /// <summary>The source Storage Container name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#source_container_name StorageObjectReplication#source_container_name}
        /// </remarks>
        [JsiiProperty(name: "sourceContainerName", typeJson: "{\"primitive\":\"string\"}")]
        string SourceContainerName
        {
            get;
        }

        /// <summary>The time after which the Block Blobs created will be copies to the destination.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#copy_blobs_created_after StorageObjectReplication#copy_blobs_created_after}
        /// </remarks>
        [JsiiProperty(name: "copyBlobsCreatedAfter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CopyBlobsCreatedAfter
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of filters prefixes, the blobs whose names begin with which will be replicated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#filter_out_blobs_with_prefix StorageObjectReplication#filter_out_blobs_with_prefix}
        /// </remarks>
        [JsiiProperty(name: "filterOutBlobsWithPrefix", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? FilterOutBlobsWithPrefix
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageObjectReplicationRules), fullyQualifiedName: "azurerm.storageObjectReplication.StorageObjectReplicationRules")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageObjectReplication.IStorageObjectReplicationRules
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The destination Storage Container name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#destination_container_name StorageObjectReplication#destination_container_name}
            /// </remarks>
            [JsiiProperty(name: "destinationContainerName", typeJson: "{\"primitive\":\"string\"}")]
            public string DestinationContainerName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The source Storage Container name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#source_container_name StorageObjectReplication#source_container_name}
            /// </remarks>
            [JsiiProperty(name: "sourceContainerName", typeJson: "{\"primitive\":\"string\"}")]
            public string SourceContainerName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time after which the Block Blobs created will be copies to the destination.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#copy_blobs_created_after StorageObjectReplication#copy_blobs_created_after}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "copyBlobsCreatedAfter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CopyBlobsCreatedAfter
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A list of filters prefixes, the blobs whose names begin with which will be replicated.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_object_replication#filter_out_blobs_with_prefix StorageObjectReplication#filter_out_blobs_with_prefix}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "filterOutBlobsWithPrefix", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? FilterOutBlobsWithPrefix
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
