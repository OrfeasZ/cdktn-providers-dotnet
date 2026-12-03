using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Image
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.image.ImageDataDisk")]
    public class ImageDataDisk : azurerm.Image.IImageDataDisk
    {
        /// <summary>The type of Storage Disk to use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#storage_type Image#storage_type}
        /// </remarks>
        [JsiiProperty(name: "storageType", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageType
        {
            get;
            set;
        }

        /// <summary>The URI in Azure storage of the blob that you want to use to create the image.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#blob_uri Image#blob_uri}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "blobUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BlobUri
        {
            get;
            set;
        }

        /// <summary>The caching mode as `ReadWrite`, `ReadOnly`, or `None`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#caching Image#caching}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "caching", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Caching
        {
            get;
            set;
        }

        /// <summary>The ID of the Disk Encryption Set which should be used to encrypt this disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#disk_encryption_set_id Image#disk_encryption_set_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "diskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DiskEncryptionSetId
        {
            get;
            set;
        }

        /// <summary>The logical unit number of the data disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#lun Image#lun}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "lun", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Lun
        {
            get;
            set;
        }

        /// <summary>The ID of the Managed Disk resource that you want to use to create the image.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#managed_disk_id Image#managed_disk_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "managedDiskId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ManagedDiskId
        {
            get;
            set;
        }

        /// <summary>The size of the image to be created. The target size can't be smaller than the source size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/image#size_gb Image#size_gb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SizeGb
        {
            get;
            set;
        }
    }
}
