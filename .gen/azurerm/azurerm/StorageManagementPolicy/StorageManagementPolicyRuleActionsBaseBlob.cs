using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageManagementPolicy
{
    [JsiiByValue(fqn: "azurerm.storageManagementPolicy.StorageManagementPolicyRuleActionsBaseBlob")]
    public class StorageManagementPolicyRuleActionsBaseBlob : azurerm.StorageManagementPolicy.IStorageManagementPolicyRuleActionsBaseBlob
    {
        private object? _autoTierToHotFromCoolEnabled;

        /// <summary>Whether a blob should automatically be tiered from cool back to hot if it's accessed again after being tiered to cool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#auto_tier_to_hot_from_cool_enabled StorageManagementPolicy#auto_tier_to_hot_from_cool_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "autoTierToHotFromCoolEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? AutoTierToHotFromCoolEnabled
        {
            get => _autoTierToHotFromCoolEnabled;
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
                _autoTierToHotFromCoolEnabled = value;
            }
        }

        /// <summary>The age in days after creation to delete the blob.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#delete_after_days_since_creation_greater_than StorageManagementPolicy#delete_after_days_since_creation_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "deleteAfterDaysSinceCreationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DeleteAfterDaysSinceCreationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last access time to delete the blob.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#delete_after_days_since_last_access_time_greater_than StorageManagementPolicy#delete_after_days_since_last_access_time_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "deleteAfterDaysSinceLastAccessTimeGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DeleteAfterDaysSinceLastAccessTimeGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last modification to delete the blob.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#delete_after_days_since_modification_greater_than StorageManagementPolicy#delete_after_days_since_modification_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "deleteAfterDaysSinceModificationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DeleteAfterDaysSinceModificationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after creation to archive storage. Supports blob currently at Hot or Cool tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_archive_after_days_since_creation_greater_than StorageManagementPolicy#tier_to_archive_after_days_since_creation_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToArchiveAfterDaysSinceCreationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToArchiveAfterDaysSinceCreationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last access time to tier blobs to archive storage.</summary>
        /// <remarks>
        /// Supports blob currently at Hot or Cool tier.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_archive_after_days_since_last_access_time_greater_than StorageManagementPolicy#tier_to_archive_after_days_since_last_access_time_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToArchiveAfterDaysSinceLastAccessTimeGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToArchiveAfterDaysSinceLastAccessTimeGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last tier change to the blobs to skip to be archived.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_archive_after_days_since_last_tier_change_greater_than StorageManagementPolicy#tier_to_archive_after_days_since_last_tier_change_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToArchiveAfterDaysSinceLastTierChangeGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToArchiveAfterDaysSinceLastTierChangeGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last modification to tier blobs to archive storage.</summary>
        /// <remarks>
        /// Supports blob currently at Hot or Cool tier.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_archive_after_days_since_modification_greater_than StorageManagementPolicy#tier_to_archive_after_days_since_modification_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToArchiveAfterDaysSinceModificationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToArchiveAfterDaysSinceModificationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after creation to cold storage. Supports blob currently at Hot tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cold_after_days_since_creation_greater_than StorageManagementPolicy#tier_to_cold_after_days_since_creation_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToColdAfterDaysSinceCreationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToColdAfterDaysSinceCreationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last access time to tier blobs to cold storage.</summary>
        /// <remarks>
        /// Supports blob currently at Hot tier.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cold_after_days_since_last_access_time_greater_than StorageManagementPolicy#tier_to_cold_after_days_since_last_access_time_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToColdAfterDaysSinceLastAccessTimeGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToColdAfterDaysSinceLastAccessTimeGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last modification to tier blobs to cold storage. Supports blob currently at Hot tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cold_after_days_since_modification_greater_than StorageManagementPolicy#tier_to_cold_after_days_since_modification_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToColdAfterDaysSinceModificationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToColdAfterDaysSinceModificationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after creation to cool storage. Supports blob currently at Hot tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cool_after_days_since_creation_greater_than StorageManagementPolicy#tier_to_cool_after_days_since_creation_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToCoolAfterDaysSinceCreationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToCoolAfterDaysSinceCreationGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last access time to tier blobs to cool storage.</summary>
        /// <remarks>
        /// Supports blob currently at Hot tier.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cool_after_days_since_last_access_time_greater_than StorageManagementPolicy#tier_to_cool_after_days_since_last_access_time_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToCoolAfterDaysSinceLastAccessTimeGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToCoolAfterDaysSinceLastAccessTimeGreaterThan
        {
            get;
            set;
        }

        /// <summary>The age in days after last modification to tier blobs to cool storage. Supports blob currently at Hot tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_management_policy#tier_to_cool_after_days_since_modification_greater_than StorageManagementPolicy#tier_to_cool_after_days_since_modification_greater_than}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tierToCoolAfterDaysSinceModificationGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TierToCoolAfterDaysSinceModificationGreaterThan
        {
            get;
            set;
        }
    }
}
