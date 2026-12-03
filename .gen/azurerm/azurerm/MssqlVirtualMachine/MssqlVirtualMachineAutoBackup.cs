using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackup")]
    public class MssqlVirtualMachineAutoBackup : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackup
    {
        /// <summary>Retention period of backups, in days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#retention_period_in_days MssqlVirtualMachine#retention_period_in_days}
        /// </remarks>
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
        public double RetentionPeriodInDays
        {
            get;
            set;
        }

        /// <summary>Access key for the Storage Account where backups will be kept.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_account_access_key MssqlVirtualMachine#storage_account_access_key}
        /// </remarks>
        [JsiiProperty(name: "storageAccountAccessKey", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageAccountAccessKey
        {
            get;
            set;
        }

        /// <summary>Blob endpoint for the Storage Account where backups will be kept.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_blob_endpoint MssqlVirtualMachine#storage_blob_endpoint}
        /// </remarks>
        [JsiiProperty(name: "storageBlobEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageBlobEndpoint
        {
            get;
            set;
        }

        /// <summary>Encryption password to use. Setting a password will enable encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#encryption_password MssqlVirtualMachine#encryption_password}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "encryptionPassword", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EncryptionPassword
        {
            get;
            set;
        }

        /// <summary>manual_schedule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#manual_schedule MssqlVirtualMachine#manual_schedule}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "manualSchedule", typeJson: "{\"fqn\":\"azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule\"}", isOptional: true)]
        public azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule? ManualSchedule
        {
            get;
            set;
        }

        private object? _systemDatabasesBackupEnabled;

        /// <summary>Include or exclude system databases from auto backup.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#system_databases_backup_enabled MssqlVirtualMachine#system_databases_backup_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemDatabasesBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? SystemDatabasesBackupEnabled
        {
            get => _systemDatabasesBackupEnabled;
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
                _systemDatabasesBackupEnabled = value;
            }
        }
    }
}
