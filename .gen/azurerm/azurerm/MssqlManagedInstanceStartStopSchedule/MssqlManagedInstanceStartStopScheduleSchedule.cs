using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlManagedInstanceStartStopSchedule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlManagedInstanceStartStopSchedule.MssqlManagedInstanceStartStopScheduleSchedule")]
    public class MssqlManagedInstanceStartStopScheduleSchedule : azurerm.MssqlManagedInstanceStartStopSchedule.IMssqlManagedInstanceStartStopScheduleSchedule
    {
        /// <summary>Start day of the schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_day MssqlManagedInstanceStartStopSchedule#start_day}
        /// </remarks>
        [JsiiProperty(name: "startDay", typeJson: "{\"primitive\":\"string\"}")]
        public string StartDay
        {
            get;
            set;
        }

        /// <summary>Start time of the schedule in 24-hour format (e.g., `08:00`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#start_time MssqlManagedInstanceStartStopSchedule#start_time}
        /// </remarks>
        [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
        public string StartTime
        {
            get;
            set;
        }

        /// <summary>Stop day of the schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_day MssqlManagedInstanceStartStopSchedule#stop_day}
        /// </remarks>
        [JsiiProperty(name: "stopDay", typeJson: "{\"primitive\":\"string\"}")]
        public string StopDay
        {
            get;
            set;
        }

        /// <summary>Stop time of the schedule in 24-hour format (e.g., `17:00`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance_start_stop_schedule#stop_time MssqlManagedInstanceStartStopSchedule#stop_time}
        /// </remarks>
        [JsiiProperty(name: "stopTime", typeJson: "{\"primitive\":\"string\"}")]
        public string StopTime
        {
            get;
            set;
        }
    }
}
