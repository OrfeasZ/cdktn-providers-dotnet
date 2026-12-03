using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolMountCifsMount")]
    public class BatchPoolMountCifsMount : azurerm.BatchPool.IBatchPoolMountCifsMount
    {
        /// <summary>The password to use for authentication against the CIFS file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#password BatchPool#password}
        /// </remarks>
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}")]
        public string Password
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

        /// <summary>The URI of the file system to mount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#source BatchPool#source}
        /// </remarks>
        [JsiiProperty(name: "source", typeJson: "{\"primitive\":\"string\"}")]
        public string Source
        {
            get;
            set;
        }

        /// <summary>The user to use for authentication against the CIFS file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#user_name BatchPool#user_name}
        /// </remarks>
        [JsiiProperty(name: "userName", typeJson: "{\"primitive\":\"string\"}")]
        public string UserName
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
