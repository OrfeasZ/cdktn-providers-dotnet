using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolMountAzureFileShare")]
    public class BatchPoolMountAzureFileShare : azurerm.BatchPool.IBatchPoolMountAzureFileShare
    {
        /// <summary>The Azure Storage Account key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_key BatchPool#account_key}
        /// </remarks>
        [JsiiProperty(name: "accountKey", typeJson: "{\"primitive\":\"string\"}")]
        public string AccountKey
        {
            get;
            set;
        }

        /// <summary>The Azure Storage Account name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#account_name BatchPool#account_name}
        /// </remarks>
        [JsiiProperty(name: "accountName", typeJson: "{\"primitive\":\"string\"}")]
        public string AccountName
        {
            get;
            set;
        }

        /// <summary>The Azure Files URL. This is of the form `https://{account}.file.core.windows.net/`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#azure_file_url BatchPool#azure_file_url}
        /// </remarks>
        [JsiiProperty(name: "azureFileUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string AzureFileUrl
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>Additional command line options to pass to the mount command.</summary>
        /// <remarks>
        /// These are <c>net use</c> options in Windows and <c>mount</c> options in Linux.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#mount_options BatchPool#mount_options}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "mountOptions", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MountOptions
        {
            get;
            set;
        }
    }
}
