using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IMssqlVirtualMachineAssessmentSchedule), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAssessmentSchedule")]
    public interface IMssqlVirtualMachineAssessmentSchedule
    {
        /// <summary>What day of the week the assessment will be run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#day_of_week MssqlVirtualMachine#day_of_week}
        /// </remarks>
        [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"string\"}")]
        string DayOfWeek
        {
            get;
        }

        /// <summary>What time the assessment will be run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#start_time MssqlVirtualMachine#start_time}
        /// </remarks>
        [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
        string StartTime
        {
            get;
        }

        /// <summary>How many months between assessment runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#monthly_occurrence MssqlVirtualMachine#monthly_occurrence}
        /// </remarks>
        [JsiiProperty(name: "monthlyOccurrence", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MonthlyOccurrence
        {
            get
            {
                return null;
            }
        }

        /// <summary>How many weeks between assessment runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#weekly_interval MssqlVirtualMachine#weekly_interval}
        /// </remarks>
        [JsiiProperty(name: "weeklyInterval", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? WeeklyInterval
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlVirtualMachineAssessmentSchedule), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineAssessmentSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlVirtualMachine.IMssqlVirtualMachineAssessmentSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>What day of the week the assessment will be run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#day_of_week MssqlVirtualMachine#day_of_week}
            /// </remarks>
            [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"string\"}")]
            public string DayOfWeek
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>What time the assessment will be run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#start_time MssqlVirtualMachine#start_time}
            /// </remarks>
            [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
            public string StartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>How many months between assessment runs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#monthly_occurrence MssqlVirtualMachine#monthly_occurrence}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "monthlyOccurrence", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MonthlyOccurrence
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>How many weeks between assessment runs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#weekly_interval MssqlVirtualMachine#weekly_interval}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "weeklyInterval", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? WeeklyInterval
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
