using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OracleAutonomousDatabase
{
    [JsiiInterface(nativeType: typeof(IOracleAutonomousDatabaseLongTermBackupSchedule), fullyQualifiedName: "azurerm.oracleAutonomousDatabase.OracleAutonomousDatabaseLongTermBackupSchedule")]
    public interface IOracleAutonomousDatabaseLongTermBackupSchedule
    {
        /// <summary>A boolean value that indicates whether the long term backup schedule is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#enabled OracleAutonomousDatabase#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        /// <summary>The schedule for automated long-term backups.</summary>
        /// <remarks>
        /// For example, if the Backup date and Time is <c>Jan 24, 2025 00:09:00 UTC</c> and this is a Tuesday, and Weekly is selected, the long-term backup will happen every Tuesday.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#repeat_cadence OracleAutonomousDatabase#repeat_cadence}
        /// </remarks>
        [JsiiProperty(name: "repeatCadence", typeJson: "{\"primitive\":\"string\"}")]
        string RepeatCadence
        {
            get;
        }

        /// <summary>The retention period in days for the Autonomous Database Backup.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#retention_period_in_days OracleAutonomousDatabase#retention_period_in_days}
        /// </remarks>
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
        double RetentionPeriodInDays
        {
            get;
        }

        /// <summary>The date and time in which the backup should be taken in ISO8601 Date Time format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#time_of_backup OracleAutonomousDatabase#time_of_backup}
        /// </remarks>
        [JsiiProperty(name: "timeOfBackup", typeJson: "{\"primitive\":\"string\"}")]
        string TimeOfBackup
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IOracleAutonomousDatabaseLongTermBackupSchedule), fullyQualifiedName: "azurerm.oracleAutonomousDatabase.OracleAutonomousDatabaseLongTermBackupSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.OracleAutonomousDatabase.IOracleAutonomousDatabaseLongTermBackupSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A boolean value that indicates whether the long term backup schedule is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#enabled OracleAutonomousDatabase#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The schedule for automated long-term backups.</summary>
            /// <remarks>
            /// For example, if the Backup date and Time is <c>Jan 24, 2025 00:09:00 UTC</c> and this is a Tuesday, and Weekly is selected, the long-term backup will happen every Tuesday.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#repeat_cadence OracleAutonomousDatabase#repeat_cadence}
            /// </remarks>
            [JsiiProperty(name: "repeatCadence", typeJson: "{\"primitive\":\"string\"}")]
            public string RepeatCadence
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The retention period in days for the Autonomous Database Backup.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#retention_period_in_days OracleAutonomousDatabase#retention_period_in_days}
            /// </remarks>
            [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
            public double RetentionPeriodInDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The date and time in which the backup should be taken in ISO8601 Date Time format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#time_of_backup OracleAutonomousDatabase#time_of_backup}
            /// </remarks>
            [JsiiProperty(name: "timeOfBackup", typeJson: "{\"primitive\":\"string\"}")]
            public string TimeOfBackup
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
