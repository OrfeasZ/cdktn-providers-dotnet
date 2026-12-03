using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedDisk
{
    [JsiiInterface(nativeType: typeof(IManagedDiskConfig), fullyQualifiedName: "azurerm.managedDisk.ManagedDiskConfig")]
    public interface IManagedDiskConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>The method to use when creating the Managed Disk.</summary>
        /// <remarks>
        /// <list type="bullet">
        /// <description><c>ImportSecure</c> - Securely import a VHD file in to the Managed Disk (VHD specified with <c>source_uri</c>). * <c>Empty</c> - Create an empty Managed Disk. * <c>Copy</c> - Copy an existing Managed Disk or snapshot (specified with <c>source_resource_id</c>). * <c>FromImage</c> - Copy a Platform Image (specified with <c>image_reference_id</c>) * <c>Restore</c> - Set by Azure Backup or Site Recovery on a restored disk (specified with <c>source_resource_id</c>). * <c>Upload</c> - Upload a VHD disk with the help of SAS URL (to be used with <c>upload_size_bytes</c>).</description>
        /// </list>
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#create_option ManagedDisk#create_option}
        /// </remarks>
        [JsiiProperty(name: "createOption", typeJson: "{\"primitive\":\"string\"}")]
        string CreateOption
        {
            get;
        }

        /// <summary>The Azure Region in which to provision the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#location ManagedDisk#location}
        /// </remarks>
        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        string Location
        {
            get;
        }

        /// <summary>The name of the Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#name ManagedDisk#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The name of the resource group in which to create the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#resource_group_name ManagedDisk#resource_group_name}
        /// </remarks>
        [JsiiProperty(name: "resourceGroupName", typeJson: "{\"primitive\":\"string\"}")]
        string ResourceGroupName
        {
            get;
        }

        /// <summary>The type of storage to use for the Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#storage_account_type ManagedDisk#storage_account_type}
        /// </remarks>
        [JsiiProperty(name: "storageAccountType", typeJson: "{\"primitive\":\"string\"}")]
        string StorageAccountType
        {
            get;
        }

        /// <summary>The ID of the Disk Access resource for using Private Endpoints on disks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_access_id ManagedDisk#disk_access_id}
        /// </remarks>
        [JsiiProperty(name: "diskAccessId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DiskAccessId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of a Disk Encryption Set which should be used to encrypt this Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_encryption_set_id ManagedDisk#disk_encryption_set_id}
        /// </remarks>
        [JsiiProperty(name: "diskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DiskEncryptionSetId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of IOPS allowed across all VMs mounting the shared disk as read-only;</summary>
        /// <remarks>
        /// only settable for UltraSSD disks and PremiumV2 disks with shared disk enabled. One operation can transfer between 4k and 256k bytes.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_iops_read_only ManagedDisk#disk_iops_read_only}
        /// </remarks>
        [JsiiProperty(name: "diskIopsReadOnly", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskIopsReadOnly
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of IOPS allowed for this disk;</summary>
        /// <remarks>
        /// only settable for UltraSSD disks and PremiumV2 disks. One operation can transfer between 4k and 256k bytes.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_iops_read_write ManagedDisk#disk_iops_read_write}
        /// </remarks>
        [JsiiProperty(name: "diskIopsReadWrite", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskIopsReadWrite
        {
            get
            {
                return null;
            }
        }

        /// <summary>The bandwidth allowed across all VMs mounting the shared disk as read-only;</summary>
        /// <remarks>
        /// only settable for UltraSSD disks and PremiumV2 disks with shared disk enabled. MBps means millions of bytes per second.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_mbps_read_only ManagedDisk#disk_mbps_read_only}
        /// </remarks>
        [JsiiProperty(name: "diskMbpsReadOnly", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskMbpsReadOnly
        {
            get
            {
                return null;
            }
        }

        /// <summary>The bandwidth allowed for this disk;</summary>
        /// <remarks>
        /// only settable for UltraSSD disks and PremiumV2 disks. MBps means millions of bytes per second.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_mbps_read_write ManagedDisk#disk_mbps_read_write}
        /// </remarks>
        [JsiiProperty(name: "diskMbpsReadWrite", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskMbpsReadWrite
        {
            get
            {
                return null;
            }
        }

        /// <summary>(Optional, Required for a new Managed Disk) Specifies the size of the Managed Disk to create in gigabytes.</summary>
        /// <remarks>
        /// If <c>create_option</c> is <c>Copy</c> or <c>FromImage</c>, then the value must be equal to or greater than the source's size. The size can only be increased.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_size_gb ManagedDisk#disk_size_gb}
        /// </remarks>
        [JsiiProperty(name: "diskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskSizeGb
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Edge Zone within the Azure Region to deploy to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#edge_zone ManagedDisk#edge_zone}
        /// </remarks>
        [JsiiProperty(name: "edgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EdgeZone
        {
            get
            {
                return null;
            }
        }

        /// <summary>encryption_settings block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#encryption_settings ManagedDisk#encryption_settings}
        /// </remarks>
        [JsiiProperty(name: "encryptionSettings", typeJson: "{\"fqn\":\"azurerm.managedDisk.ManagedDiskEncryptionSettings\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ManagedDisk.IManagedDiskEncryptionSettings? EncryptionSettings
        {
            get
            {
                return null;
            }
        }

        /// <summary>ID of a Gallery Image Version to copy when `create_option` is `FromImage`.</summary>
        /// <remarks>
        /// This field cannot be specified if image_reference_id is specified.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#gallery_image_reference_id ManagedDisk#gallery_image_reference_id}
        /// </remarks>
        [JsiiProperty(name: "galleryImageReferenceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? GalleryImageReferenceId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The HyperV Generation of the Disk when the source of an `Import` or `Copy` operation targets a source that contains an operating system.</summary>
        /// <remarks>
        /// For <c>ImportSecure</c> it must be set to <c>V2</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#hyper_v_generation ManagedDisk#hyper_v_generation}
        /// </remarks>
        [JsiiProperty(name: "hyperVGeneration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HyperVGeneration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#id ManagedDisk#id}.</summary>
        /// <remarks>
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Id
        {
            get
            {
                return null;
            }
        }

        /// <summary>ID of an existing platform/marketplace disk image to copy when `create_option` is `FromImage`.</summary>
        /// <remarks>
        /// This field cannot be specified if gallery_image_reference_id is specified.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#image_reference_id ManagedDisk#image_reference_id}
        /// </remarks>
        [JsiiProperty(name: "imageReferenceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ImageReferenceId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Logical Sector Size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#logical_sector_size ManagedDisk#logical_sector_size}
        /// </remarks>
        [JsiiProperty(name: "logicalSectorSize", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? LogicalSectorSize
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number of VMs that can attach to the disk at the same time.</summary>
        /// <remarks>
        /// Value greater than one indicates a disk that can be mounted on multiple VMs at the same time.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#max_shares ManagedDisk#max_shares}
        /// </remarks>
        [JsiiProperty(name: "maxShares", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxShares
        {
            get
            {
                return null;
            }
        }

        /// <summary>Policy for accessing the disk via network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#network_access_policy ManagedDisk#network_access_policy}
        /// </remarks>
        [JsiiProperty(name: "networkAccessPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NetworkAccessPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether On-Demand Bursting is enabled for the Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#on_demand_bursting_enabled ManagedDisk#on_demand_bursting_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "onDemandBurstingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? OnDemandBurstingEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether this Managed Disk should be optimized for frequent disk attachments (where a disk is attached/detached more than 5 times in a day).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#optimized_frequent_attach_enabled ManagedDisk#optimized_frequent_attach_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "optimizedFrequentAttachEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? OptimizedFrequentAttachEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A value when the source of an `Import`, `ImportSecure` or `Copy` operation targets a source that contains an operating system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#os_type ManagedDisk#os_type}
        /// </remarks>
        [JsiiProperty(name: "osType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OsType
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Performance Plus is enabled for this Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#performance_plus_enabled ManagedDisk#performance_plus_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "performancePlusEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PerformancePlusEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether it is allowed to access the disk via public network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#public_network_access_enabled ManagedDisk#public_network_access_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "publicNetworkAccessEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PublicNetworkAccessEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Disk Encryption Set which should be used to Encrypt this OS Disk when the Virtual Machine is a Confidential VM.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#secure_vm_disk_encryption_set_id ManagedDisk#secure_vm_disk_encryption_set_id}
        /// </remarks>
        [JsiiProperty(name: "secureVmDiskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SecureVmDiskEncryptionSetId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Security Type of the Managed Disk when it is used for a Confidential VM.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#security_type ManagedDisk#security_type}
        /// </remarks>
        [JsiiProperty(name: "securityType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SecurityType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of an existing Managed Disk or Snapshot to copy when `create_option` is `Copy` or the recovery point to restore when `create_option` is `Restore`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#source_resource_id ManagedDisk#source_resource_id}
        /// </remarks>
        [JsiiProperty(name: "sourceResourceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SourceResourceId
        {
            get
            {
                return null;
            }
        }

        /// <summary>URI to a valid VHD file to be used when `create_option` is `Import` or `ImportSecure`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#source_uri ManagedDisk#source_uri}
        /// </remarks>
        [JsiiProperty(name: "sourceUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SourceUri
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Storage Account where the `source_uri` is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#storage_account_id ManagedDisk#storage_account_id}
        /// </remarks>
        [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StorageAccountId
        {
            get
            {
                return null;
            }
        }

        /// <summary>A mapping of tags which should be assigned to the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#tags ManagedDisk#tags}
        /// </remarks>
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get
            {
                return null;
            }
        }

        /// <summary>The disk performance tier to use. This feature is currently supported only for premium SSDs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#tier ManagedDisk#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Tier
        {
            get
            {
                return null;
            }
        }

        /// <summary>timeouts block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#timeouts ManagedDisk#timeouts}
        /// </remarks>
        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.managedDisk.ManagedDiskTimeouts\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ManagedDisk.IManagedDiskTimeouts? Timeouts
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Trusted Launch is enabled for the Managed Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#trusted_launch_enabled ManagedDisk#trusted_launch_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "trustedLaunchEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? TrustedLaunchEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The size of the Managed Disk to create in bytes.</summary>
        /// <remarks>
        /// Source disk size could be calculated with <c>ls -l</c> or <c>wc -c</c>. More information can be found at <a href="https://learn.microsoft.com/azure/virtual-machines/linux/disks-upload-vhd-to-managed-disk-cli#copy-a-managed-disk">Copy a Managed Disk</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#upload_size_bytes ManagedDisk#upload_size_bytes}
        /// </remarks>
        [JsiiProperty(name: "uploadSizeBytes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? UploadSizeBytes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The availability zone to deploy to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#zone ManagedDisk#zone}
        /// </remarks>
        [JsiiProperty(name: "zone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Zone
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IManagedDiskConfig), fullyQualifiedName: "azurerm.managedDisk.ManagedDiskConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.ManagedDisk.IManagedDiskConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The method to use when creating the Managed Disk.</summary>
            /// <remarks>
            /// <list type="bullet">
            /// <description><c>ImportSecure</c> - Securely import a VHD file in to the Managed Disk (VHD specified with <c>source_uri</c>). * <c>Empty</c> - Create an empty Managed Disk. * <c>Copy</c> - Copy an existing Managed Disk or snapshot (specified with <c>source_resource_id</c>). * <c>FromImage</c> - Copy a Platform Image (specified with <c>image_reference_id</c>) * <c>Restore</c> - Set by Azure Backup or Site Recovery on a restored disk (specified with <c>source_resource_id</c>). * <c>Upload</c> - Upload a VHD disk with the help of SAS URL (to be used with <c>upload_size_bytes</c>).</description>
            /// </list>
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#create_option ManagedDisk#create_option}
            /// </remarks>
            [JsiiProperty(name: "createOption", typeJson: "{\"primitive\":\"string\"}")]
            public string CreateOption
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Region in which to provision the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#location ManagedDisk#location}
            /// </remarks>
            [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
            public string Location
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#name ManagedDisk#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the resource group in which to create the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#resource_group_name ManagedDisk#resource_group_name}
            /// </remarks>
            [JsiiProperty(name: "resourceGroupName", typeJson: "{\"primitive\":\"string\"}")]
            public string ResourceGroupName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of storage to use for the Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#storage_account_type ManagedDisk#storage_account_type}
            /// </remarks>
            [JsiiProperty(name: "storageAccountType", typeJson: "{\"primitive\":\"string\"}")]
            public string StorageAccountType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the Disk Access resource for using Private Endpoints on disks.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_access_id ManagedDisk#disk_access_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskAccessId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DiskAccessId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of a Disk Encryption Set which should be used to encrypt this Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_encryption_set_id ManagedDisk#disk_encryption_set_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DiskEncryptionSetId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The number of IOPS allowed across all VMs mounting the shared disk as read-only;</summary>
            /// <remarks>
            /// only settable for UltraSSD disks and PremiumV2 disks with shared disk enabled. One operation can transfer between 4k and 256k bytes.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_iops_read_only ManagedDisk#disk_iops_read_only}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskIopsReadOnly", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskIopsReadOnly
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of IOPS allowed for this disk;</summary>
            /// <remarks>
            /// only settable for UltraSSD disks and PremiumV2 disks. One operation can transfer between 4k and 256k bytes.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_iops_read_write ManagedDisk#disk_iops_read_write}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskIopsReadWrite", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskIopsReadWrite
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The bandwidth allowed across all VMs mounting the shared disk as read-only;</summary>
            /// <remarks>
            /// only settable for UltraSSD disks and PremiumV2 disks with shared disk enabled. MBps means millions of bytes per second.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_mbps_read_only ManagedDisk#disk_mbps_read_only}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskMbpsReadOnly", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskMbpsReadOnly
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The bandwidth allowed for this disk;</summary>
            /// <remarks>
            /// only settable for UltraSSD disks and PremiumV2 disks. MBps means millions of bytes per second.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_mbps_read_write ManagedDisk#disk_mbps_read_write}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskMbpsReadWrite", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskMbpsReadWrite
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>(Optional, Required for a new Managed Disk) Specifies the size of the Managed Disk to create in gigabytes.</summary>
            /// <remarks>
            /// If <c>create_option</c> is <c>Copy</c> or <c>FromImage</c>, then the value must be equal to or greater than the source's size. The size can only be increased.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#disk_size_gb ManagedDisk#disk_size_gb}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskSizeGb
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The Edge Zone within the Azure Region to deploy to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#edge_zone ManagedDisk#edge_zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "edgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EdgeZone
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>encryption_settings block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#encryption_settings ManagedDisk#encryption_settings}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "encryptionSettings", typeJson: "{\"fqn\":\"azurerm.managedDisk.ManagedDiskEncryptionSettings\"}", isOptional: true)]
            public azurerm.ManagedDisk.IManagedDiskEncryptionSettings? EncryptionSettings
            {
                get => GetInstanceProperty<azurerm.ManagedDisk.IManagedDiskEncryptionSettings?>();
            }

            /// <summary>ID of a Gallery Image Version to copy when `create_option` is `FromImage`.</summary>
            /// <remarks>
            /// This field cannot be specified if image_reference_id is specified.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#gallery_image_reference_id ManagedDisk#gallery_image_reference_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "galleryImageReferenceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? GalleryImageReferenceId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The HyperV Generation of the Disk when the source of an `Import` or `Copy` operation targets a source that contains an operating system.</summary>
            /// <remarks>
            /// For <c>ImportSecure</c> it must be set to <c>V2</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#hyper_v_generation ManagedDisk#hyper_v_generation}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "hyperVGeneration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HyperVGeneration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#id ManagedDisk#id}.</summary>
            /// <remarks>
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Id
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>ID of an existing platform/marketplace disk image to copy when `create_option` is `FromImage`.</summary>
            /// <remarks>
            /// This field cannot be specified if gallery_image_reference_id is specified.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#image_reference_id ManagedDisk#image_reference_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "imageReferenceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ImageReferenceId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Logical Sector Size.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#logical_sector_size ManagedDisk#logical_sector_size}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logicalSectorSize", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? LogicalSectorSize
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum number of VMs that can attach to the disk at the same time.</summary>
            /// <remarks>
            /// Value greater than one indicates a disk that can be mounted on multiple VMs at the same time.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#max_shares ManagedDisk#max_shares}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxShares", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxShares
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Policy for accessing the disk via network.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#network_access_policy ManagedDisk#network_access_policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "networkAccessPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NetworkAccessPolicy
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether On-Demand Bursting is enabled for the Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#on_demand_bursting_enabled ManagedDisk#on_demand_bursting_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "onDemandBurstingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? OnDemandBurstingEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether this Managed Disk should be optimized for frequent disk attachments (where a disk is attached/detached more than 5 times in a day).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#optimized_frequent_attach_enabled ManagedDisk#optimized_frequent_attach_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "optimizedFrequentAttachEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? OptimizedFrequentAttachEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A value when the source of an `Import`, `ImportSecure` or `Copy` operation targets a source that contains an operating system.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#os_type ManagedDisk#os_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "osType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OsType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether Performance Plus is enabled for this Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#performance_plus_enabled ManagedDisk#performance_plus_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "performancePlusEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? PerformancePlusEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether it is allowed to access the disk via public network.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#public_network_access_enabled ManagedDisk#public_network_access_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "publicNetworkAccessEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? PublicNetworkAccessEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The ID of the Disk Encryption Set which should be used to Encrypt this OS Disk when the Virtual Machine is a Confidential VM.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#secure_vm_disk_encryption_set_id ManagedDisk#secure_vm_disk_encryption_set_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "secureVmDiskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SecureVmDiskEncryptionSetId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Security Type of the Managed Disk when it is used for a Confidential VM.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#security_type ManagedDisk#security_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "securityType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SecurityType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of an existing Managed Disk or Snapshot to copy when `create_option` is `Copy` or the recovery point to restore when `create_option` is `Restore`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#source_resource_id ManagedDisk#source_resource_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sourceResourceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SourceResourceId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>URI to a valid VHD file to be used when `create_option` is `Import` or `ImportSecure`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#source_uri ManagedDisk#source_uri}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sourceUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SourceUri
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Storage Account where the `source_uri` is located.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#storage_account_id ManagedDisk#storage_account_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StorageAccountId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A mapping of tags which should be assigned to the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#tags ManagedDisk#tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Tags
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The disk performance tier to use. This feature is currently supported only for premium SSDs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#tier ManagedDisk#tier}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Tier
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>timeouts block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#timeouts ManagedDisk#timeouts}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.managedDisk.ManagedDiskTimeouts\"}", isOptional: true)]
            public azurerm.ManagedDisk.IManagedDiskTimeouts? Timeouts
            {
                get => GetInstanceProperty<azurerm.ManagedDisk.IManagedDiskTimeouts?>();
            }

            /// <summary>Whether Trusted Launch is enabled for the Managed Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#trusted_launch_enabled ManagedDisk#trusted_launch_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "trustedLaunchEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? TrustedLaunchEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The size of the Managed Disk to create in bytes.</summary>
            /// <remarks>
            /// Source disk size could be calculated with <c>ls -l</c> or <c>wc -c</c>. More information can be found at <a href="https://learn.microsoft.com/azure/virtual-machines/linux/disks-upload-vhd-to-managed-disk-cli#copy-a-managed-disk">Copy a Managed Disk</a>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#upload_size_bytes ManagedDisk#upload_size_bytes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "uploadSizeBytes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? UploadSizeBytes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The availability zone to deploy to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#zone ManagedDisk#zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "zone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Zone
            {
                get => GetInstanceProperty<string?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
