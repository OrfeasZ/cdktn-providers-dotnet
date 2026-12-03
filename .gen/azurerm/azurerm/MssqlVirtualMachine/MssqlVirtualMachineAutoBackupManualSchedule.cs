using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAutoBackupManualSchedule")]
    public class MssqlVirtualMachineAutoBackupManualSchedule : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAutoBackupManualSchedule
    {
        /// <summary>Frequency of full backups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_frequency MssqlVirtualMachine#full_backup_frequency}
        /// </remarks>
        [JsiiProperty(name: "fullBackupFrequency", typeJson: "{\"primitive\":\"string\"}")]
        public string FullBackupFrequency
        {
            get;
            set;
        }

        /// <summary>Start hour of a given day during which full backups can take place.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_start_hour MssqlVirtualMachine#full_backup_start_hour}
        /// </remarks>
        [JsiiProperty(name: "fullBackupStartHour", typeJson: "{\"primitive\":\"number\"}")]
        public double FullBackupStartHour
        {
            get;
            set;
        }

        /// <summary>Duration of the time window of a given day during which full backups can take place, in hours.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#full_backup_window_in_hours MssqlVirtualMachine#full_backup_window_in_hours}
        /// </remarks>
        [JsiiProperty(name: "fullBackupWindowInHours", typeJson: "{\"primitive\":\"number\"}")]
        public double FullBackupWindowInHours
        {
            get;
            set;
        }

        /// <summary>Frequency of log backups, in minutes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#log_backup_frequency_in_minutes MssqlVirtualMachine#log_backup_frequency_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "logBackupFrequencyInMinutes", typeJson: "{\"primitive\":\"number\"}")]
        public double LogBackupFrequencyInMinutes
        {
            get;
            set;
        }

        /// <summary>A list of days on which backup can take place.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#days_of_week MssqlVirtualMachine#days_of_week}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? DaysOfWeek
        {
            get;
            set;
        }
    }
}
