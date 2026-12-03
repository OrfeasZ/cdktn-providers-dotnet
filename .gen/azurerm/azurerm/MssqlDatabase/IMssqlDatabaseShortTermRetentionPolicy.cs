using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlDatabase
{
    [JsiiInterface(nativeType: typeof(IMssqlDatabaseShortTermRetentionPolicy), fullyQualifiedName: "azurerm.mssqlDatabase.MssqlDatabaseShortTermRetentionPolicy")]
    public interface IMssqlDatabaseShortTermRetentionPolicy
    {
        /// <summary>Point In Time Restore configuration. Value has to be between `1` and `35`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#retention_days MssqlDatabase#retention_days}
        /// </remarks>
        [JsiiProperty(name: "retentionDays", typeJson: "{\"primitive\":\"number\"}")]
        double RetentionDays
        {
            get;
        }

        /// <summary>The hours between each differential backup.</summary>
        /// <remarks>
        /// This is only applicable to live databases but not dropped databases. Value has to be <c>12</c> or <c>24</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#backup_interval_in_hours MssqlDatabase#backup_interval_in_hours}
        /// </remarks>
        [JsiiProperty(name: "backupIntervalInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? BackupIntervalInHours
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlDatabaseShortTermRetentionPolicy), fullyQualifiedName: "azurerm.mssqlDatabase.MssqlDatabaseShortTermRetentionPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlDatabase.IMssqlDatabaseShortTermRetentionPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Point In Time Restore configuration. Value has to be between `1` and `35`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#retention_days MssqlDatabase#retention_days}
            /// </remarks>
            [JsiiProperty(name: "retentionDays", typeJson: "{\"primitive\":\"number\"}")]
            public double RetentionDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The hours between each differential backup.</summary>
            /// <remarks>
            /// This is only applicable to live databases but not dropped databases. Value has to be <c>12</c> or <c>24</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#backup_interval_in_hours MssqlDatabase#backup_interval_in_hours}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "backupIntervalInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? BackupIntervalInHours
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
