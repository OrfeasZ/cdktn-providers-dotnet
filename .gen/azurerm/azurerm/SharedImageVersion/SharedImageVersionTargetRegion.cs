using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SharedImageVersion
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.sharedImageVersion.SharedImageVersionTargetRegion")]
    public class SharedImageVersionTargetRegion : azurerm.SharedImageVersion.ISharedImageVersionTargetRegion
    {
        /// <summary>The Azure Region in which this Image Version should exist.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#name SharedImageVersion#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The number of replicas of the Image Version to be created per region.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#regional_replica_count SharedImageVersion#regional_replica_count}
        /// </remarks>
        [JsiiProperty(name: "regionalReplicaCount", typeJson: "{\"primitive\":\"number\"}")]
        public double RegionalReplicaCount
        {
            get;
            set;
        }

        /// <summary>The ID of the Disk Encryption Set to encrypt the Image Version in the target region.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#disk_encryption_set_id SharedImageVersion#disk_encryption_set_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "diskEncryptionSetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DiskEncryptionSetId
        {
            get;
            set;
        }

        private object? _excludeFromLatestEnabled;

        /// <summary>Whether this Shared Image Version should be excluded when querying for the `latest` version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#exclude_from_latest_enabled SharedImageVersion#exclude_from_latest_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "excludeFromLatestEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? ExcludeFromLatestEnabled
        {
            get => _excludeFromLatestEnabled;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _excludeFromLatestEnabled = value;
            }
        }

        /// <summary>The Storage Account type for the image version.</summary>
        /// <remarks>
        /// You can store all of your image version replicas in Zone Redundant Storage by specifying <c>Standard_ZRS</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#storage_account_type SharedImageVersion#storage_account_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountType
        {
            get;
            set;
        }
    }
}
