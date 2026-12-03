using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomanageConfiguration
{
    [JsiiInterface(nativeType: typeof(IAutomanageConfigurationBackupSchedulePolicy), fullyQualifiedName: "azurerm.automanageConfiguration.AutomanageConfigurationBackupSchedulePolicy")]
    public interface IAutomanageConfigurationBackupSchedulePolicy
    {
        /// <summary>The schedule policy type of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_policy_type AutomanageConfiguration#schedule_policy_type}
        /// </remarks>
        [JsiiProperty(name: "schedulePolicyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SchedulePolicyType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The schedule run days of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_days AutomanageConfiguration#schedule_run_days}
        /// </remarks>
        [JsiiProperty(name: "scheduleRunDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ScheduleRunDays
        {
            get
            {
                return null;
            }
        }

        /// <summary>The schedule run frequency of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_frequency AutomanageConfiguration#schedule_run_frequency}
        /// </remarks>
        [JsiiProperty(name: "scheduleRunFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScheduleRunFrequency
        {
            get
            {
                return null;
            }
        }

        /// <summary>The schedule run times of the backup policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_times AutomanageConfiguration#schedule_run_times}
        /// </remarks>
        [JsiiProperty(name: "scheduleRunTimes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ScheduleRunTimes
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAutomanageConfigurationBackupSchedulePolicy), fullyQualifiedName: "azurerm.automanageConfiguration.AutomanageConfigurationBackupSchedulePolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.AutomanageConfiguration.IAutomanageConfigurationBackupSchedulePolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The schedule policy type of the backup policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_policy_type AutomanageConfiguration#schedule_policy_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "schedulePolicyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SchedulePolicyType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The schedule run days of the backup policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_days AutomanageConfiguration#schedule_run_days}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scheduleRunDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ScheduleRunDays
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The schedule run frequency of the backup policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_frequency AutomanageConfiguration#schedule_run_frequency}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scheduleRunFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScheduleRunFrequency
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The schedule run times of the backup policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#schedule_run_times AutomanageConfiguration#schedule_run_times}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scheduleRunTimes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ScheduleRunTimes
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
