using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OracleAutonomousDatabase
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.oracleAutonomousDatabase.OracleAutonomousDatabaseLongTermBackupSchedule")]
    public class OracleAutonomousDatabaseLongTermBackupSchedule : azurerm.OracleAutonomousDatabase.IOracleAutonomousDatabaseLongTermBackupSchedule
    {
        private object _enabled;

        /// <summary>A boolean value that indicates whether the long term backup schedule is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#enabled OracleAutonomousDatabase#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public object Enabled
        {
            get => _enabled;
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
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _enabled = value;
            }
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
            get;
            set;
        }

        /// <summary>The retention period in days for the Autonomous Database Backup.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#retention_period_in_days OracleAutonomousDatabase#retention_period_in_days}
        /// </remarks>
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
        public double RetentionPeriodInDays
        {
            get;
            set;
        }

        /// <summary>The date and time in which the backup should be taken in ISO8601 Date Time format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_autonomous_database#time_of_backup OracleAutonomousDatabase#time_of_backup}
        /// </remarks>
        [JsiiProperty(name: "timeOfBackup", typeJson: "{\"primitive\":\"string\"}")]
        public string TimeOfBackup
        {
            get;
            set;
        }
    }
}
