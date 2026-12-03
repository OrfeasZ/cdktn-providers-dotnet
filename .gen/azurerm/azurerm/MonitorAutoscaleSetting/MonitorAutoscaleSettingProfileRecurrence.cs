using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorAutoscaleSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorAutoscaleSetting.MonitorAutoscaleSettingProfileRecurrence")]
    public class MonitorAutoscaleSettingProfileRecurrence : azurerm.MonitorAutoscaleSetting.IMonitorAutoscaleSettingProfileRecurrence
    {
        /// <summary>A list of days that this profile takes effect on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#days MonitorAutoscaleSetting#days}
        /// </remarks>
        [JsiiProperty(name: "days", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Days
        {
            get;
            set;
        }

        /// <summary>A list containing a single item, which specifies the Hour interval at which this recurrence should be triggered (in 24-hour time).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#hours MonitorAutoscaleSetting#hours}
        /// </remarks>
        [JsiiProperty(name: "hours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        public double[] Hours
        {
            get;
            set;
        }

        /// <summary>A list containing a single item which specifies the Minute interval at which this recurrence should be triggered.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#minutes MonitorAutoscaleSetting#minutes}
        /// </remarks>
        [JsiiProperty(name: "minutes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        public double[] Minutes
        {
            get;
            set;
        }

        /// <summary>The Time Zone used for the `hours` field. A list of [possible values can be found here](https://learn.microsoft.com/rest/api/monitor/autoscale-settings/create-or-update?view=rest-monitor-2022-10-01&amp;tabs=HTTP#recurrentschedule).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#timezone MonitorAutoscaleSetting#timezone}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timezone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Timezone
        {
            get;
            set;
        }
    }
}
