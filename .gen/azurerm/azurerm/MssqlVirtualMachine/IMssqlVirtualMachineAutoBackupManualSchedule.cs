using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IMssqlVirtualMachineAutoBackupManualSchedule), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule")]
    public interface IMssqlVirtualMachineAutoBackupManualSchedule
    {
        /// <summary>Frequency of full backups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_frequency MssqlVirtualMachine#full_backup_frequency}
        /// </remarks>
        [JsiiProperty(name: "fullBackupFrequency", typeJson: "{\"primitive\":\"string\"}")]
        string FullBackupFrequency
        {
            get;
        }

        /// <summary>Start hour of a given day during which full backups can take place.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_start_hour MssqlVirtualMachine#full_backup_start_hour}
        /// </remarks>
        [JsiiProperty(name: "fullBackupStartHour", typeJson: "{\"primitive\":\"number\"}")]
        double FullBackupStartHour
        {
            get;
        }

        /// <summary>Duration of the time window of a given day during which full backups can take place, in hours.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_window_in_hours MssqlVirtualMachine#full_backup_window_in_hours}
        /// </remarks>
        [JsiiProperty(name: "fullBackupWindowInHours", typeJson: "{\"primitive\":\"number\"}")]
        double FullBackupWindowInHours
        {
            get;
        }

        /// <summary>Frequency of log backups, in minutes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#log_backup_frequency_in_minutes MssqlVirtualMachine#log_backup_frequency_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "logBackupFrequencyInMinutes", typeJson: "{\"primitive\":\"number\"}")]
        double LogBackupFrequencyInMinutes
        {
            get;
        }

        /// <summary>A list of days on which backup can take place.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#days_of_week MssqlVirtualMachine#days_of_week}
        /// </remarks>
        [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? DaysOfWeek
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlVirtualMachineAutoBackupManualSchedule), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Frequency of full backups.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_frequency MssqlVirtualMachine#full_backup_frequency}
            /// </remarks>
            [JsiiProperty(name: "fullBackupFrequency", typeJson: "{\"primitive\":\"string\"}")]
            public string FullBackupFrequency
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Start hour of a given day during which full backups can take place.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_start_hour MssqlVirtualMachine#full_backup_start_hour}
            /// </remarks>
            [JsiiProperty(name: "fullBackupStartHour", typeJson: "{\"primitive\":\"number\"}")]
            public double FullBackupStartHour
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Duration of the time window of a given day during which full backups can take place, in hours.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_window_in_hours MssqlVirtualMachine#full_backup_window_in_hours}
            /// </remarks>
            [JsiiProperty(name: "fullBackupWindowInHours", typeJson: "{\"primitive\":\"number\"}")]
            public double FullBackupWindowInHours
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Frequency of log backups, in minutes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#log_backup_frequency_in_minutes MssqlVirtualMachine#log_backup_frequency_in_minutes}
            /// </remarks>
            [JsiiProperty(name: "logBackupFrequencyInMinutes", typeJson: "{\"primitive\":\"number\"}")]
            public double LogBackupFrequencyInMinutes
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>A list of days on which backup can take place.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#days_of_week MssqlVirtualMachine#days_of_week}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? DaysOfWeek
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
