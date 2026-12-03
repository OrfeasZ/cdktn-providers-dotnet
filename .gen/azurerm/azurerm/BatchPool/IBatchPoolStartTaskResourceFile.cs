using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolStartTaskResourceFile), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskResourceFile")]
    public interface IBatchPoolStartTaskResourceFile
    {
        /// <summary>The Storage Container name in the auto Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#auto_storage_container_name BatchPool#auto_storage_container_name}
        /// </remarks>
        [JsiiProperty(name: "autoStorageContainerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AutoStorageContainerName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The blob prefix to use when downloading blobs from an Azure Storage Container.</summary>
        /// <remarks>
        /// Only the blobs whose names begin with the specified prefix will be downloaded. The property is valid only when <c>auto_storage_container_name</c> or <c>storage_container_url</c> is used. This prefix can be a partial filename or a subdirectory. If a prefix is not specified, all the files in the container will be downloaded.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#blob_prefix BatchPool#blob_prefix}
        /// </remarks>
        [JsiiProperty(name: "blobPrefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BlobPrefix
        {
            get
            {
                return null;
            }
        }

        /// <summary>The file permission mode represented as a string in octal format (e.g. `"0644"`). This property applies only to files being downloaded to Linux compute nodes. It will be ignored if it is specified for a `resource_file` which will be downloaded to a Windows node. If this property is not specified for a Linux node, then a default value of 0770 is applied to the file.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#file_mode BatchPool#file_mode}
        /// </remarks>
        [JsiiProperty(name: "fileMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? FileMode
        {
            get
            {
                return null;
            }
        }

        /// <summary>The location on the compute node to which to download the file, relative to the task's working directory.</summary>
        /// <remarks>
        /// If the <c>http_url</c> property is specified, the <c>file_path</c> is required and describes the path which the file will be downloaded to, including the filename. Otherwise, if the <c>auto_storage_container_name</c> or <c>storage_container_url</c> property is specified, <c>file_path</c> is optional and is the directory to download the files to. In the case where <c>file_path</c> is used as a directory, any directory structure already associated with the input data will be retained in full and appended to the specified filePath directory. The specified relative path cannot break out of the task's working directory (for example by using <c>.</c>).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#file_path BatchPool#file_path}
        /// </remarks>
        [JsiiProperty(name: "filePath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? FilePath
        {
            get
            {
                return null;
            }
        }

        /// <summary>The URL of the file to download.</summary>
        /// <remarks>
        /// If the URL is Azure Blob Storage, it must be readable using anonymous access; that is, the Batch service does not present any credentials when downloading the blob. There are two ways to get such a URL for a blob in Azure storage: include a Shared Access Signature (SAS) granting read permissions on the blob, or set the ACL for the blob or its container to allow public access.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#http_url BatchPool#http_url}
        /// </remarks>
        [JsiiProperty(name: "httpUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpUrl
        {
            get
            {
                return null;
            }
        }

        /// <summary>The URL of the blob container within Azure Blob Storage.</summary>
        /// <remarks>
        /// This URL must be readable and listable using anonymous access; that is, the Batch service does not present any credentials when downloading the blob. There are two ways to get such a URL for a blob in Azure storage: include a Shared Access Signature (SAS) granting read and list permissions on the blob, or set the ACL for the blob or its container to allow public access.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#storage_container_url BatchPool#storage_container_url}
        /// </remarks>
        [JsiiProperty(name: "storageContainerUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StorageContainerUrl
        {
            get
            {
                return null;
            }
        }

        /// <summary>An identity reference from pool's User Assigned Managed Identity list.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#user_assigned_identity_id BatchPool#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserAssignedIdentityId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolStartTaskResourceFile), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskResourceFile")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolStartTaskResourceFile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Storage Container name in the auto Storage Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#auto_storage_container_name BatchPool#auto_storage_container_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "autoStorageContainerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AutoStorageContainerName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The blob prefix to use when downloading blobs from an Azure Storage Container.</summary>
            /// <remarks>
            /// Only the blobs whose names begin with the specified prefix will be downloaded. The property is valid only when <c>auto_storage_container_name</c> or <c>storage_container_url</c> is used. This prefix can be a partial filename or a subdirectory. If a prefix is not specified, all the files in the container will be downloaded.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#blob_prefix BatchPool#blob_prefix}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "blobPrefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BlobPrefix
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The file permission mode represented as a string in octal format (e.g. `"0644"`). This property applies only to files being downloaded to Linux compute nodes. It will be ignored if it is specified for a `resource_file` which will be downloaded to a Windows node. If this property is not specified for a Linux node, then a default value of 0770 is applied to the file.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#file_mode BatchPool#file_mode}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fileMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? FileMode
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The location on the compute node to which to download the file, relative to the task's working directory.</summary>
            /// <remarks>
            /// If the <c>http_url</c> property is specified, the <c>file_path</c> is required and describes the path which the file will be downloaded to, including the filename. Otherwise, if the <c>auto_storage_container_name</c> or <c>storage_container_url</c> property is specified, <c>file_path</c> is optional and is the directory to download the files to. In the case where <c>file_path</c> is used as a directory, any directory structure already associated with the input data will be retained in full and appended to the specified filePath directory. The specified relative path cannot break out of the task's working directory (for example by using <c>.</c>).
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#file_path BatchPool#file_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "filePath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? FilePath
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The URL of the file to download.</summary>
            /// <remarks>
            /// If the URL is Azure Blob Storage, it must be readable using anonymous access; that is, the Batch service does not present any credentials when downloading the blob. There are two ways to get such a URL for a blob in Azure storage: include a Shared Access Signature (SAS) granting read permissions on the blob, or set the ACL for the blob or its container to allow public access.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#http_url BatchPool#http_url}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpUrl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The URL of the blob container within Azure Blob Storage.</summary>
            /// <remarks>
            /// This URL must be readable and listable using anonymous access; that is, the Batch service does not present any credentials when downloading the blob. There are two ways to get such a URL for a blob in Azure storage: include a Shared Access Signature (SAS) granting read and list permissions on the blob, or set the ACL for the blob or its container to allow public access.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#storage_container_url BatchPool#storage_container_url}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "storageContainerUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StorageContainerUrl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>An identity reference from pool's User Assigned Managed Identity list.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#user_assigned_identity_id BatchPool#user_assigned_identity_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserAssignedIdentityId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
