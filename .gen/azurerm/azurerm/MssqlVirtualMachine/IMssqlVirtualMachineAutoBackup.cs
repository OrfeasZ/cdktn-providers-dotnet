using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IMssqlVirtualMachineAutoBackup), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackup")]
    public interface IMssqlVirtualMachineAutoBackup
    {
        /// <summary>Retention period of backups, in days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#retention_period_in_days MssqlVirtualMachine#retention_period_in_days}
        /// </remarks>
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
        double RetentionPeriodInDays
        {
            get;
        }

        /// <summary>Access key for the Storage Account where backups will be kept.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_account_access_key MssqlVirtualMachine#storage_account_access_key}
        /// </remarks>
        [JsiiProperty(name: "storageAccountAccessKey", typeJson: "{\"primitive\":\"string\"}")]
        string StorageAccountAccessKey
        {
            get;
        }

        /// <summary>Blob endpoint for the Storage Account where backups will be kept.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_blob_endpoint MssqlVirtualMachine#storage_blob_endpoint}
        /// </remarks>
        [JsiiProperty(name: "storageBlobEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        string StorageBlobEndpoint
        {
            get;
        }

        /// <summary>Encryption password to use. Setting a password will enable encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#encryption_password MssqlVirtualMachine#encryption_password}
        /// </remarks>
        [JsiiProperty(name: "encryptionPassword", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EncryptionPassword
        {
            get
            {
                return null;
            }
        }

        /// <summary>manual_schedule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#manual_schedule MssqlVirtualMachine#manual_schedule}
        /// </remarks>
        [JsiiProperty(name: "manualSchedule", typeJson: "{\"fqn\":\"azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule? ManualSchedule
        {
            get
            {
                return null;
            }
        }

        /// <summary>Include or exclude system databases from auto backup.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#system_databases_backup_enabled MssqlVirtualMachine#system_databases_backup_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "systemDatabasesBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SystemDatabasesBackupEnabled
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlVirtualMachineAutoBackup), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackup")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackup
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Retention period of backups, in days.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#retention_period_in_days MssqlVirtualMachine#retention_period_in_days}
            /// </remarks>
            [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
            public double RetentionPeriodInDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Access key for the Storage Account where backups will be kept.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_account_access_key MssqlVirtualMachine#storage_account_access_key}
            /// </remarks>
            [JsiiProperty(name: "storageAccountAccessKey", typeJson: "{\"primitive\":\"string\"}")]
            public string StorageAccountAccessKey
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Blob endpoint for the Storage Account where backups will be kept.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#storage_blob_endpoint MssqlVirtualMachine#storage_blob_endpoint}
            /// </remarks>
            [JsiiProperty(name: "storageBlobEndpoint", typeJson: "{\"primitive\":\"string\"}")]
            public string StorageBlobEndpoint
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Encryption password to use. Setting a password will enable encryption.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#encryption_password MssqlVirtualMachine#encryption_password}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "encryptionPassword", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EncryptionPassword
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>manual_schedule block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#manual_schedule MssqlVirtualMachine#manual_schedule}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "manualSchedule", typeJson: "{\"fqn\":\"azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule\"}", isOptional: true)]
            public azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule? ManualSchedule
            {
                get => GetInstanceProperty<azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule?>();
            }

            /// <summary>Include or exclude system databases from auto backup.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#system_databases_backup_enabled MssqlVirtualMachine#system_databases_backup_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "systemDatabasesBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SystemDatabasesBackupEnabled
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
