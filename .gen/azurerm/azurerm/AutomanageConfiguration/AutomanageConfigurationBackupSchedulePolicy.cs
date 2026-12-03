using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomanageConfiguration
{
    [JsiiByValue(fqn: "azurerm.automanageConfiguration.AutomanageConfigurationBackupSchedulePolicy")]
    public class AutomanageConfigurationBackupSchedulePolicy : azurerm.AutomanageConfiguration.IAutomanageConfigurationBackupSchedulePolicy
    {
        /// <summary>The schedule policy type of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_policy_type AutomanageConfiguration#schedule_policy_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "schedulePolicyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SchedulePolicyType
        {
            get;
            set;
        }

        /// <summary>The schedule run days of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_days AutomanageConfiguration#schedule_run_days}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scheduleRunDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ScheduleRunDays
        {
            get;
            set;
        }

        /// <summary>The schedule run frequency of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_frequency AutomanageConfiguration#schedule_run_frequency}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scheduleRunFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ScheduleRunFrequency
        {
            get;
            set;
        }

        /// <summary>The schedule run times of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_times AutomanageConfiguration#schedule_run_times}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scheduleRunTimes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ScheduleRunTimes
        {
            get;
            set;
        }
    }
}
