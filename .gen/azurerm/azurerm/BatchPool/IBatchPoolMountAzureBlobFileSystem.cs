using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolMountAzureBlobFileSystem), fullyQualifiedName: "azurerm.batchPool.BatchPoolMountAzureBlobFileSystem")]
    public interface IBatchPoolMountAzureBlobFileSystem
    {
        /// <summary>The Azure Storage Account name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_name BatchPool#account_name}
        /// </remarks>
        [JsiiProperty(name: "accountName", typeJson: "{\"primitive\":\"string\"}")]
        string AccountName
        {
            get;
        }

        /// <summary>The Azure Blob Storage Container name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#container_name BatchPool#container_name}
        /// </remarks>
        [JsiiProperty(name: "containerName", typeJson: "{\"primitive\":\"string\"}")]
        string ContainerName
        {
            get;
        }

        /// <summary>The relative path on compute node where the file system will be mounted.</summary>
        /// <remarks>
        /// All file systems are mounted relative to the Batch mounts directory, accessible via the <c>AZ_BATCH_NODE_MOUNTS_DIR</c> environment variable.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#relative_mount_path BatchPool#relative_mount_path}
        /// </remarks>
        [JsiiProperty(name: "relativeMountPath", typeJson: "{\"primitive\":\"string\"}")]
        string RelativeMountPath
        {
            get;
        }

        /// <summary>The Azure Storage Account key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_key BatchPool#account_key}
        /// </remarks>
        [JsiiProperty(name: "accountKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AccountKey
        {
            get
            {
                return null;
            }
        }

        /// <summary>Additional command line options to pass to the mount command.</summary>
        /// <remarks>
        /// These are <c>net use</c> options in Windows and <c>mount</c> options in Linux.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#blobfuse_options BatchPool#blobfuse_options}
        /// </remarks>
        [JsiiProperty(name: "blobfuseOptions", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BlobfuseOptions
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ARM resource ID of the User Assigned Identity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#identity_id BatchPool#identity_id}
        /// </remarks>
        [JsiiProperty(name: "identityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? IdentityId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Azure Storage SAS token.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#sas_key BatchPool#sas_key}
        /// </remarks>
        [JsiiProperty(name: "sasKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SasKey
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolMountAzureBlobFileSystem), fullyQualifiedName: "azurerm.batchPool.BatchPoolMountAzureBlobFileSystem")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolMountAzureBlobFileSystem
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Storage Account name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_name BatchPool#account_name}
            /// </remarks>
            [JsiiProperty(name: "accountName", typeJson: "{\"primitive\":\"string\"}")]
            public string AccountName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Blob Storage Container name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#container_name BatchPool#container_name}
            /// </remarks>
            [JsiiProperty(name: "containerName", typeJson: "{\"primitive\":\"string\"}")]
            public string ContainerName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The relative path on compute node where the file system will be mounted.</summary>
            /// <remarks>
            /// All file systems are mounted relative to the Batch mounts directory, accessible via the <c>AZ_BATCH_NODE_MOUNTS_DIR</c> environment variable.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#relative_mount_path BatchPool#relative_mount_path}
            /// </remarks>
            [JsiiProperty(name: "relativeMountPath", typeJson: "{\"primitive\":\"string\"}")]
            public string RelativeMountPath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Storage Account key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_key BatchPool#account_key}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "accountKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AccountKey
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Additional command line options to pass to the mount command.</summary>
            /// <remarks>
            /// These are <c>net use</c> options in Windows and <c>mount</c> options in Linux.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#blobfuse_options BatchPool#blobfuse_options}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "blobfuseOptions", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BlobfuseOptions
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ARM resource ID of the User Assigned Identity.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#identity_id BatchPool#identity_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "identityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? IdentityId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Azure Storage SAS token.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#sas_key BatchPool#sas_key}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sasKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SasKey
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
