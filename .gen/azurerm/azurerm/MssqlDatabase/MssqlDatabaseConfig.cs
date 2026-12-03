using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlDatabase
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlDatabase.MssqlDatabaseConfig")]
    public class MssqlDatabaseConfig : azurerm.MssqlDatabase.IMssqlDatabaseConfig
    {
        /// <summary>The name of the MS SQL Database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#name MssqlDatabase#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The ID of the MS SQL Server on which to create the database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#server_id MssqlDatabase#server_id}
        /// </remarks>
        [JsiiProperty(name: "serverId", typeJson: "{\"primitive\":\"string\"}")]
        public string ServerId
        {
            get;
            set;
        }

        /// <summary>Time in minutes after which database is automatically paused.</summary>
        /// <remarks>
        /// A value of <c>-1</c> means that automatic pause is disabled. This property is only settable for Serverless databases.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#auto_pause_delay_in_minutes MssqlDatabase#auto_pause_delay_in_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "autoPauseDelayInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? AutoPauseDelayInMinutes
        {
            get;
            set;
        }

        /// <summary>The collation of the database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#collation MssqlDatabase#collation}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "collation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Collation
        {
            get;
            set;
        }

        /// <summary>The create mode of the database. Mutually exclusive with `import`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#create_mode MssqlDatabase#create_mode}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "createMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CreateMode
        {
            get;
            set;
        }

        /// <summary>The ID of the source database from which to create the new database.</summary>
        /// <remarks>
        /// This should only be used for databases with <c>create_mode</c> values that use another database as reference.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#creation_source_database_id MssqlDatabase#creation_source_database_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "creationSourceDatabaseId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CreationSourceDatabaseId
        {
            get;
            set;
        }

        /// <summary>The ID of the elastic pool containing this database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#elastic_pool_id MssqlDatabase#elastic_pool_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "elasticPoolId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ElasticPoolId
        {
            get;
            set;
        }

        /// <summary>The type of enclave to be used by the elastic pool.</summary>
        /// <remarks>
        /// When <c>enclave_type</c> is not specified (e.g., the default) enclaves are not enabled on the database. Once enabled (e.g., by specifying <c>Default</c> or <c>VBS</c>) removing the <c>enclave_type</c> field from the configuration file will force the creation of a new resource.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#enclave_type MssqlDatabase#enclave_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "enclaveType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EnclaveType
        {
            get;
            set;
        }

        private object? _geoBackupEnabled;

        /// <summary>A boolean that specifies if the Geo Backup Policy is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#geo_backup_enabled MssqlDatabase#geo_backup_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "geoBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? GeoBackupEnabled
        {
            get => _geoBackupEnabled;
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
                _geoBackupEnabled = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#id MssqlDatabase#id}.</summary>
        /// <remarks>
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Id
        {
            get;
            set;
        }

        /// <summary>identity block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#identity MssqlDatabase#identity}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "identity", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseIdentity\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseIdentity? Identity
        {
            get;
            set;
        }

        /// <summary>import block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#import MssqlDatabase#import}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "import", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseImport\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseImport? Import
        {
            get;
            set;
        }

        private object? _ledgerEnabled;

        /// <summary>A boolean that specifies if this is a ledger database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#ledger_enabled MssqlDatabase#ledger_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ledgerEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? LedgerEnabled
        {
            get => _ledgerEnabled;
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
                _ledgerEnabled = value;
            }
        }

        /// <summary>The license type applied to this database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#license_type MssqlDatabase#license_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "licenseType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LicenseType
        {
            get;
            set;
        }

        /// <summary>long_term_retention_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#long_term_retention_policy MssqlDatabase#long_term_retention_policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "longTermRetentionPolicy", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseLongTermRetentionPolicy\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseLongTermRetentionPolicy? LongTermRetentionPolicy
        {
            get;
            set;
        }

        /// <summary>The name of the Public Maintenance Configuration window to apply to the database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#maintenance_configuration_name MssqlDatabase#maintenance_configuration_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maintenanceConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MaintenanceConfigurationName
        {
            get;
            set;
        }

        /// <summary>The max size of the database in gigabytes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#max_size_gb MssqlDatabase#max_size_gb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxSizeGb
        {
            get;
            set;
        }

        /// <summary>Minimal capacity that database will always have allocated, if not paused. This property is only settable for Serverless databases.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#min_capacity MssqlDatabase#min_capacity}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "minCapacity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MinCapacity
        {
            get;
            set;
        }

        /// <summary>The number of readonly secondary replicas associated with the database to which readonly application intent connections may be routed.</summary>
        /// <remarks>
        /// This property is only settable for Hyperscale edition databases.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#read_replica_count MssqlDatabase#read_replica_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "readReplicaCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ReadReplicaCount
        {
            get;
            set;
        }

        private object? _readScale;

        /// <summary>If enabled, connections that have application intent set to readonly in their connection string may be routed to a readonly secondary replica.</summary>
        /// <remarks>
        /// This property is only settable for Premium and Business Critical databases.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#read_scale MssqlDatabase#read_scale}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "readScale", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? ReadScale
        {
            get => _readScale;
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
                _readScale = value;
            }
        }

        /// <summary>The ID of the database to be recovered. This property is only applicable when the `create_mode` is `Recovery`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#recover_database_id MssqlDatabase#recover_database_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recoverDatabaseId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecoverDatabaseId
        {
            get;
            set;
        }

        /// <summary>The ID of the Recovery Services Recovery Point ID to be restored.</summary>
        /// <remarks>
        /// This property is only applicable when the <c>create_mode</c> is <c>Recovery</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#recovery_point_id MssqlDatabase#recovery_point_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recoveryPointId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecoveryPointId
        {
            get;
            set;
        }

        /// <summary>The ID of the database to be restored. This property is only applicable when the `create_mode` is `Restore`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#restore_dropped_database_id MssqlDatabase#restore_dropped_database_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "restoreDroppedDatabaseId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RestoreDroppedDatabaseId
        {
            get;
            set;
        }

        /// <summary>The ID of the long term retention backup to be restored.</summary>
        /// <remarks>
        /// This property is only applicable when the <c>create_mode</c> is <c>RestoreLongTermRetentionBackup</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#restore_long_term_retention_backup_id MssqlDatabase#restore_long_term_retention_backup_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "restoreLongTermRetentionBackupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RestoreLongTermRetentionBackupId
        {
            get;
            set;
        }

        /// <summary>The point in time (ISO8601 format) of the source database that will be restored to create the new database.</summary>
        /// <remarks>
        /// This property is only settable for <c>create_mode</c>= <c>PointInTimeRestore</c> databases.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#restore_point_in_time MssqlDatabase#restore_point_in_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "restorePointInTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RestorePointInTime
        {
            get;
            set;
        }

        /// <summary>The name of the sample schema to apply when creating this database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#sample_name MssqlDatabase#sample_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sampleName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SampleName
        {
            get;
            set;
        }

        /// <summary>How the replica of this database is made.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#secondary_type MssqlDatabase#secondary_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "secondaryType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SecondaryType
        {
            get;
            set;
        }

        /// <summary>short_term_retention_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#short_term_retention_policy MssqlDatabase#short_term_retention_policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "shortTermRetentionPolicy", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseShortTermRetentionPolicy\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseShortTermRetentionPolicy? ShortTermRetentionPolicy
        {
            get;
            set;
        }

        /// <summary>The name of the SKU used by the database.</summary>
        /// <remarks>
        /// For example, <c>GP_S_Gen5_2</c>, <c>HS_Gen4_1</c>, <c>BC_Gen5_2</c>, <c>ElasticPool</c>, <c>Basic</c>, <c>S0</c>, <c>P2</c>, <c>DW100c</c>, <c>DS100</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#sku_name MssqlDatabase#sku_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "skuName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SkuName
        {
            get;
            set;
        }

        /// <summary>The Storage Account type used to store backups for this database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#storage_account_type MssqlDatabase#storage_account_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountType
        {
            get;
            set;
        }

        /// <summary>A mapping of tags which should be assigned to the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#tags MssqlDatabase#tags}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get;
            set;
        }

        /// <summary>threat_detection_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#threat_detection_policy MssqlDatabase#threat_detection_policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "threatDetectionPolicy", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseThreatDetectionPolicy\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseThreatDetectionPolicy? ThreatDetectionPolicy
        {
            get;
            set;
        }

        /// <summary>timeouts block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#timeouts MssqlDatabase#timeouts}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.mssqlDatabase.MssqlDatabaseTimeouts\"}", isOptional: true)]
        public azurerm.MssqlDatabase.IMssqlDatabaseTimeouts? Timeouts
        {
            get;
            set;
        }

        private object? _transparentDataEncryptionEnabled;

        /// <summary>If set to true, Transparent Data Encryption will be enabled on the database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#transparent_data_encryption_enabled MssqlDatabase#transparent_data_encryption_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "transparentDataEncryptionEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? TransparentDataEncryptionEnabled
        {
            get => _transparentDataEncryptionEnabled;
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
                _transparentDataEncryptionEnabled = value;
            }
        }

        private object? _transparentDataEncryptionKeyAutomaticRotationEnabled;

        /// <summary>Boolean flag to specify whether TDE automatically rotates the encryption Key to latest version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#transparent_data_encryption_key_automatic_rotation_enabled MssqlDatabase#transparent_data_encryption_key_automatic_rotation_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "transparentDataEncryptionKeyAutomaticRotationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? TransparentDataEncryptionKeyAutomaticRotationEnabled
        {
            get => _transparentDataEncryptionKeyAutomaticRotationEnabled;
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
                _transparentDataEncryptionKeyAutomaticRotationEnabled = value;
            }
        }

        /// <summary>The fully versioned `Key Vault` `Key` URL (e.g. `'https://&lt;YourVaultName&gt;.vault.azure.net/keys/&lt;YourKeyName&gt;/&lt;YourKeyVersion&gt;`) to be used as the `Customer Managed Key` (CMK/BYOK) for the `Transparent Data Encryption` (TDE) layer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#transparent_data_encryption_key_vault_key_id MssqlDatabase#transparent_data_encryption_key_vault_key_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "transparentDataEncryptionKeyVaultKeyId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TransparentDataEncryptionKeyVaultKeyId
        {
            get;
            set;
        }

        private object? _zoneRedundant;

        /// <summary>Whether this database is zone redundant, which means the replicas of this database will be spread across multiple Availability Zones.</summary>
        /// <remarks>
        /// This property is only settable for Premium and Business Critical databases.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#zone_redundant MssqlDatabase#zone_redundant}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "zoneRedundant", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? ZoneRedundant
        {
            get => _zoneRedundant;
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
                _zoneRedundant = value;
            }
        }

        private object? _connection;

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
        public object? Connection
        {
            get => _connection;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.ISSHProvisionerConnection cast_cd4240:
                            break;
                        case Io.Cdktn.IWinrmProvisionerConnection cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.ISSHProvisionerConnection).FullName}, {typeof(Io.Cdktn.IWinrmProvisionerConnection).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _connection = value;
            }
        }

        private object? _count;

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
        public object? Count
        {
            get => _count;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case double cast_cd4240:
                            break;
                        case byte cast_cd4240:
                            break;
                        case decimal cast_cd4240:
                            break;
                        case float cast_cd4240:
                            break;
                        case int cast_cd4240:
                            break;
                        case long cast_cd4240:
                            break;
                        case sbyte cast_cd4240:
                            break;
                        case short cast_cd4240:
                            break;
                        case uint cast_cd4240:
                            break;
                        case ulong cast_cd4240:
                            break;
                        case ushort cast_cd4240:
                            break;
                        case Io.Cdktn.TerraformCount cast_cd4240:
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: double, {typeof(Io.Cdktn.TerraformCount).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _count = value;
            }
        }

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
        public Io.Cdktn.ITerraformDependable[]? DependsOn
        {
            get;
            set;
        }

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
        public Io.Cdktn.ITerraformIterator? ForEach
        {
            get;
            set;
        }

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
        public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
        {
            get;
            set;
        }

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
        public Io.Cdktn.TerraformProvider? Provider
        {
            get;
            set;
        }

        private object[]? _provisioners;

        /// <remarks>
        /// <strong>Stability</strong>: Experimental
        /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
        public object[]? Provisioners
        {
            get => _provisioners;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    for (var __idx_cd4240 = 0 ; __idx_cd4240 < value.Length ; __idx_cd4240++)
                    {
                        switch (value[__idx_cd4240])
                        {
                            case Io.Cdktn.IFileProvisioner cast_e9c63e:
                                break;
                            case Io.Cdktn.ILocalExecProvisioner cast_e9c63e:
                                break;
                            case Io.Cdktn.IRemoteExecProvisioner cast_e9c63e:
                                break;
                            case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_e9c63e:
                                // Not enough information to type-check...
                                break;
                            case null:
                                throw new System.ArgumentException($"Expected {nameof(value)}[{__idx_cd4240}] to be one of: {typeof(Io.Cdktn.IFileProvisioner).FullName}, {typeof(Io.Cdktn.ILocalExecProvisioner).FullName}, {typeof(Io.Cdktn.IRemoteExecProvisioner).FullName}; received null", nameof(value));
                            default:
                                throw new System.ArgumentException($"Expected {nameof(value)}[{__idx_cd4240}] to be one of: {typeof(Io.Cdktn.IFileProvisioner).FullName}, {typeof(Io.Cdktn.ILocalExecProvisioner).FullName}, {typeof(Io.Cdktn.IRemoteExecProvisioner).FullName}; received {value[__idx_cd4240].GetType().FullName}", nameof(value));
                        }
                    }
                }
                _provisioners = value;
            }
        }
    }
}
