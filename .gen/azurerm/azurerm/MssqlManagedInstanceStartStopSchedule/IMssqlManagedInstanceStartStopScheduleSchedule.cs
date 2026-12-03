using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlManagedInstanceStartStopSchedule
{
    [JsiiInterface(nativeType: typeof(IMssqlManagedInstanceStartStopScheduleSchedule), fullyQualifiedName: "azurerm.mssqlManagedInstanceStartStopSchedule.MssqlManagedInstanceStartStopScheduleSchedule")]
    public interface IMssqlManagedInstanceStartStopScheduleSchedule
    {
        /// <summary>Start day of the schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_day MssqlManagedInstanceStartStopSchedule#start_day}
        /// </remarks>
        [JsiiProperty(name: "startDay", typeJson: "{\"primitive\":\"string\"}")]
        string StartDay
        {
            get;
        }

        /// <summary>Start time of the schedule in 24-hour format (e.g., `08:00`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_time MssqlManagedInstanceStartStopSchedule#start_time}
        /// </remarks>
        [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
        string StartTime
        {
            get;
        }

        /// <summary>Stop day of the schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_day MssqlManagedInstanceStartStopSchedule#stop_day}
        /// </remarks>
        [JsiiProperty(name: "stopDay", typeJson: "{\"primitive\":\"string\"}")]
        string StopDay
        {
            get;
        }

        /// <summary>Stop time of the schedule in 24-hour format (e.g., `17:00`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_time MssqlManagedInstanceStartStopSchedule#stop_time}
        /// </remarks>
        [JsiiProperty(name: "stopTime", typeJson: "{\"primitive\":\"string\"}")]
        string StopTime
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlManagedInstanceStartStopScheduleSchedule), fullyQualifiedName: "azurerm.mssqlManagedInstanceStartStopSchedule.MssqlManagedInstanceStartStopScheduleSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlManagedInstanceStartStopSchedule.IMssqlManagedInstanceStartStopScheduleSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Start day of the schedule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_day MssqlManagedInstanceStartStopSchedule#start_day}
            /// </remarks>
            [JsiiProperty(name: "startDay", typeJson: "{\"primitive\":\"string\"}")]
            public string StartDay
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Start time of the schedule in 24-hour format (e.g., `08:00`).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_time MssqlManagedInstanceStartStopSchedule#start_time}
            /// </remarks>
            [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
            public string StartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Stop day of the schedule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_day MssqlManagedInstanceStartStopSchedule#stop_day}
            /// </remarks>
            [JsiiProperty(name: "stopDay", typeJson: "{\"primitive\":\"string\"}")]
            public string StopDay
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Stop time of the schedule in 24-hour format (e.g., `17:00`).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_time MssqlManagedInstanceStartStopSchedule#stop_time}
            /// </remarks>
            [JsiiProperty(name: "stopTime", typeJson: "{\"primitive\":\"string\"}")]
            public string StopTime
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
