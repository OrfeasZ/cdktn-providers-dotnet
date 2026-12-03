using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualDesktopScalingPlan
{
    [JsiiInterface(nativeType: typeof(IVirtualDesktopScalingPlanSchedule), fullyQualifiedName: "azurerm.virtualDesktopScalingPlan.VirtualDesktopScalingPlanSchedule")]
    public interface IVirtualDesktopScalingPlanSchedule
    {
        /// <summary>A list of days of the week on which this schedule will be used.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#days_of_week VirtualDesktopScalingPlan#days_of_week}
        /// </remarks>
        [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] DaysOfWeek
        {
            get;
        }

        /// <summary>The name of the schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#name VirtualDesktopScalingPlan#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The load balancing algorithm to use during Off-Peak Hours.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#off_peak_load_balancing_algorithm VirtualDesktopScalingPlan#off_peak_load_balancing_algorithm}
        /// </remarks>
        [JsiiProperty(name: "offPeakLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        string OffPeakLoadBalancingAlgorithm
        {
            get;
        }

        /// <summary>The time at which Off-Peak scaling will begin.</summary>
        /// <remarks>
        /// This is also the end-time for the Ramp-Down period. The time must be specified in <c>HH:MM</c> format.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#off_peak_start_time VirtualDesktopScalingPlan#off_peak_start_time}
        /// </remarks>
        [JsiiProperty(name: "offPeakStartTime", typeJson: "{\"primitive\":\"string\"}")]
        string OffPeakStartTime
        {
            get;
        }

        /// <summary>The load balancing algorithm to use during Peak Hours.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#peak_load_balancing_algorithm VirtualDesktopScalingPlan#peak_load_balancing_algorithm}
        /// </remarks>
        [JsiiProperty(name: "peakLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        string PeakLoadBalancingAlgorithm
        {
            get;
        }

        /// <summary>The time at which Peak scaling will begin.</summary>
        /// <remarks>
        /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#peak_start_time VirtualDesktopScalingPlan#peak_start_time}
        /// </remarks>
        [JsiiProperty(name: "peakStartTime", typeJson: "{\"primitive\":\"string\"}")]
        string PeakStartTime
        {
            get;
        }

        /// <summary>This is the value in percentage of used host pool capacity that will be considered to evaluate whether to turn on/off Virtual Machines during the ramp-down and off-peak hours.</summary>
        /// <remarks>
        /// For example, if capacity threshold is specified as 60% and your total host pool capacity is 100 sessions, autoscale will turn on additional session hosts once the host pool exceeds a load of 60 sessions.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_capacity_threshold_percent VirtualDesktopScalingPlan#ramp_down_capacity_threshold_percent}
        /// </remarks>
        [JsiiProperty(name: "rampDownCapacityThresholdPercent", typeJson: "{\"primitive\":\"number\"}")]
        double RampDownCapacityThresholdPercent
        {
            get;
        }

        /// <summary>Whether users will be forced to log-off session hosts once the `ramp_down_wait_time_minutes` value has been exceeded during the Ramp-Down period.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_force_logoff_users VirtualDesktopScalingPlan#ramp_down_force_logoff_users}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "rampDownForceLogoffUsers", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object RampDownForceLogoffUsers
        {
            get;
        }

        /// <summary>The load balancing algorithm to use during the Ramp-Down period.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_load_balancing_algorithm VirtualDesktopScalingPlan#ramp_down_load_balancing_algorithm}
        /// </remarks>
        [JsiiProperty(name: "rampDownLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        string RampDownLoadBalancingAlgorithm
        {
            get;
        }

        /// <summary>The minimum percentage of session host Virtual Machines that you would like to get to for ramp-down and off-peak hours.</summary>
        /// <remarks>
        /// For example, if Minimum percentage of hosts is specified as 10% and total number of session hosts in your host pool is 10, autoscale will ensure a minimum of 1 session host is available to take user connections.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_minimum_hosts_percent VirtualDesktopScalingPlan#ramp_down_minimum_hosts_percent}
        /// </remarks>
        [JsiiProperty(name: "rampDownMinimumHostsPercent", typeJson: "{\"primitive\":\"number\"}")]
        double RampDownMinimumHostsPercent
        {
            get;
        }

        /// <summary>The notification message to send to users during Ramp-Down period when they are required to log-off.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_notification_message VirtualDesktopScalingPlan#ramp_down_notification_message}
        /// </remarks>
        [JsiiProperty(name: "rampDownNotificationMessage", typeJson: "{\"primitive\":\"string\"}")]
        string RampDownNotificationMessage
        {
            get;
        }

        /// <summary>The time at which Ramp-Down scaling will begin.</summary>
        /// <remarks>
        /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_start_time VirtualDesktopScalingPlan#ramp_down_start_time}
        /// </remarks>
        [JsiiProperty(name: "rampDownStartTime", typeJson: "{\"primitive\":\"string\"}")]
        string RampDownStartTime
        {
            get;
        }

        /// <summary>Controls Session Host shutdown behaviour during Ramp-Down period.</summary>
        /// <remarks>
        /// Session Hosts can either be shutdown when all sessions on the Session Host have ended, or when there are no Active sessions left on the Session Host.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_stop_hosts_when VirtualDesktopScalingPlan#ramp_down_stop_hosts_when}
        /// </remarks>
        [JsiiProperty(name: "rampDownStopHostsWhen", typeJson: "{\"primitive\":\"string\"}")]
        string RampDownStopHostsWhen
        {
            get;
        }

        /// <summary>The number of minutes during Ramp-Down period that autoscale will wait after setting the session host VMs to drain mode, notifying any currently signed in users to save their work before forcing the users to logoff.</summary>
        /// <remarks>
        /// Once all user sessions on the session host VM have been logged off, Autoscale will shut down the VM.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_wait_time_minutes VirtualDesktopScalingPlan#ramp_down_wait_time_minutes}
        /// </remarks>
        [JsiiProperty(name: "rampDownWaitTimeMinutes", typeJson: "{\"primitive\":\"number\"}")]
        double RampDownWaitTimeMinutes
        {
            get;
        }

        /// <summary>The load balancing algorithm to use during the Ramp-Up period.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_load_balancing_algorithm VirtualDesktopScalingPlan#ramp_up_load_balancing_algorithm}
        /// </remarks>
        [JsiiProperty(name: "rampUpLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        string RampUpLoadBalancingAlgorithm
        {
            get;
        }

        /// <summary>The time at which Ramp-Up scaling will begin.</summary>
        /// <remarks>
        /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_start_time VirtualDesktopScalingPlan#ramp_up_start_time}
        /// </remarks>
        [JsiiProperty(name: "rampUpStartTime", typeJson: "{\"primitive\":\"string\"}")]
        string RampUpStartTime
        {
            get;
        }

        /// <summary>This is the value of percentage of used host pool capacity that will be considered to evaluate whether to turn on/off Virtual Machines during the ramp-up and peak hours.</summary>
        /// <remarks>
        /// For example, if capacity threshold is specified as <c>60%</c> and your total host pool capacity is <c>100</c> sessions, autoscale will turn on additional session hosts once the host pool exceeds a load of <c>60</c> sessions.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_capacity_threshold_percent VirtualDesktopScalingPlan#ramp_up_capacity_threshold_percent}
        /// </remarks>
        [JsiiProperty(name: "rampUpCapacityThresholdPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RampUpCapacityThresholdPercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimum percentage of session host Virtual Machines to start during ramp-up for peak hours.</summary>
        /// <remarks>
        /// For example, if Minimum percentage of hosts is specified as <c>10%</c> and total number of session hosts in your host pool is <c>10</c>, autoscale will ensure a minimum of <c>1</c> session host is available to take user connections.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_minimum_hosts_percent VirtualDesktopScalingPlan#ramp_up_minimum_hosts_percent}
        /// </remarks>
        [JsiiProperty(name: "rampUpMinimumHostsPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RampUpMinimumHostsPercent
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualDesktopScalingPlanSchedule), fullyQualifiedName: "azurerm.virtualDesktopScalingPlan.VirtualDesktopScalingPlanSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualDesktopScalingPlan.IVirtualDesktopScalingPlanSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of days of the week on which this schedule will be used.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#days_of_week VirtualDesktopScalingPlan#days_of_week}
            /// </remarks>
            [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] DaysOfWeek
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The name of the schedule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#name VirtualDesktopScalingPlan#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The load balancing algorithm to use during Off-Peak Hours.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#off_peak_load_balancing_algorithm VirtualDesktopScalingPlan#off_peak_load_balancing_algorithm}
            /// </remarks>
            [JsiiProperty(name: "offPeakLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
            public string OffPeakLoadBalancingAlgorithm
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time at which Off-Peak scaling will begin.</summary>
            /// <remarks>
            /// This is also the end-time for the Ramp-Down period. The time must be specified in <c>HH:MM</c> format.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#off_peak_start_time VirtualDesktopScalingPlan#off_peak_start_time}
            /// </remarks>
            [JsiiProperty(name: "offPeakStartTime", typeJson: "{\"primitive\":\"string\"}")]
            public string OffPeakStartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The load balancing algorithm to use during Peak Hours.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#peak_load_balancing_algorithm VirtualDesktopScalingPlan#peak_load_balancing_algorithm}
            /// </remarks>
            [JsiiProperty(name: "peakLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
            public string PeakLoadBalancingAlgorithm
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time at which Peak scaling will begin.</summary>
            /// <remarks>
            /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#peak_start_time VirtualDesktopScalingPlan#peak_start_time}
            /// </remarks>
            [JsiiProperty(name: "peakStartTime", typeJson: "{\"primitive\":\"string\"}")]
            public string PeakStartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>This is the value in percentage of used host pool capacity that will be considered to evaluate whether to turn on/off Virtual Machines during the ramp-down and off-peak hours.</summary>
            /// <remarks>
            /// For example, if capacity threshold is specified as 60% and your total host pool capacity is 100 sessions, autoscale will turn on additional session hosts once the host pool exceeds a load of 60 sessions.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_capacity_threshold_percent VirtualDesktopScalingPlan#ramp_down_capacity_threshold_percent}
            /// </remarks>
            [JsiiProperty(name: "rampDownCapacityThresholdPercent", typeJson: "{\"primitive\":\"number\"}")]
            public double RampDownCapacityThresholdPercent
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Whether users will be forced to log-off session hosts once the `ramp_down_wait_time_minutes` value has been exceeded during the Ramp-Down period.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_force_logoff_users VirtualDesktopScalingPlan#ramp_down_force_logoff_users}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "rampDownForceLogoffUsers", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object RampDownForceLogoffUsers
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The load balancing algorithm to use during the Ramp-Down period.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_load_balancing_algorithm VirtualDesktopScalingPlan#ramp_down_load_balancing_algorithm}
            /// </remarks>
            [JsiiProperty(name: "rampDownLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
            public string RampDownLoadBalancingAlgorithm
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The minimum percentage of session host Virtual Machines that you would like to get to for ramp-down and off-peak hours.</summary>
            /// <remarks>
            /// For example, if Minimum percentage of hosts is specified as 10% and total number of session hosts in your host pool is 10, autoscale will ensure a minimum of 1 session host is available to take user connections.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_minimum_hosts_percent VirtualDesktopScalingPlan#ramp_down_minimum_hosts_percent}
            /// </remarks>
            [JsiiProperty(name: "rampDownMinimumHostsPercent", typeJson: "{\"primitive\":\"number\"}")]
            public double RampDownMinimumHostsPercent
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The notification message to send to users during Ramp-Down period when they are required to log-off.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_notification_message VirtualDesktopScalingPlan#ramp_down_notification_message}
            /// </remarks>
            [JsiiProperty(name: "rampDownNotificationMessage", typeJson: "{\"primitive\":\"string\"}")]
            public string RampDownNotificationMessage
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time at which Ramp-Down scaling will begin.</summary>
            /// <remarks>
            /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_start_time VirtualDesktopScalingPlan#ramp_down_start_time}
            /// </remarks>
            [JsiiProperty(name: "rampDownStartTime", typeJson: "{\"primitive\":\"string\"}")]
            public string RampDownStartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Controls Session Host shutdown behaviour during Ramp-Down period.</summary>
            /// <remarks>
            /// Session Hosts can either be shutdown when all sessions on the Session Host have ended, or when there are no Active sessions left on the Session Host.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_stop_hosts_when VirtualDesktopScalingPlan#ramp_down_stop_hosts_when}
            /// </remarks>
            [JsiiProperty(name: "rampDownStopHostsWhen", typeJson: "{\"primitive\":\"string\"}")]
            public string RampDownStopHostsWhen
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The number of minutes during Ramp-Down period that autoscale will wait after setting the session host VMs to drain mode, notifying any currently signed in users to save their work before forcing the users to logoff.</summary>
            /// <remarks>
            /// Once all user sessions on the session host VM have been logged off, Autoscale will shut down the VM.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_down_wait_time_minutes VirtualDesktopScalingPlan#ramp_down_wait_time_minutes}
            /// </remarks>
            [JsiiProperty(name: "rampDownWaitTimeMinutes", typeJson: "{\"primitive\":\"number\"}")]
            public double RampDownWaitTimeMinutes
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The load balancing algorithm to use during the Ramp-Up period.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_load_balancing_algorithm VirtualDesktopScalingPlan#ramp_up_load_balancing_algorithm}
            /// </remarks>
            [JsiiProperty(name: "rampUpLoadBalancingAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
            public string RampUpLoadBalancingAlgorithm
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The time at which Ramp-Up scaling will begin.</summary>
            /// <remarks>
            /// This is also the end-time for the Ramp-Up period. The time must be specified in <c>HH:MM</c> format.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_start_time VirtualDesktopScalingPlan#ramp_up_start_time}
            /// </remarks>
            [JsiiProperty(name: "rampUpStartTime", typeJson: "{\"primitive\":\"string\"}")]
            public string RampUpStartTime
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>This is the value of percentage of used host pool capacity that will be considered to evaluate whether to turn on/off Virtual Machines during the ramp-up and peak hours.</summary>
            /// <remarks>
            /// For example, if capacity threshold is specified as <c>60%</c> and your total host pool capacity is <c>100</c> sessions, autoscale will turn on additional session hosts once the host pool exceeds a load of <c>60</c> sessions.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_capacity_threshold_percent VirtualDesktopScalingPlan#ramp_up_capacity_threshold_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rampUpCapacityThresholdPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RampUpCapacityThresholdPercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The minimum percentage of session host Virtual Machines to start during ramp-up for peak hours.</summary>
            /// <remarks>
            /// For example, if Minimum percentage of hosts is specified as <c>10%</c> and total number of session hosts in your host pool is <c>10</c>, autoscale will ensure a minimum of <c>1</c> session host is available to take user connections.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_desktop_scaling_plan#ramp_up_minimum_hosts_percent VirtualDesktopScalingPlan#ramp_up_minimum_hosts_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rampUpMinimumHostsPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RampUpMinimumHostsPercent
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
