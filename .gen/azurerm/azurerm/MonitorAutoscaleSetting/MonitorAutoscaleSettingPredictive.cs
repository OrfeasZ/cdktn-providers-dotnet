using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorAutoscaleSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorAutoscaleSetting.MonitorAutoscaleSettingPredictive")]
    public class MonitorAutoscaleSettingPredictive : azurerm.MonitorAutoscaleSetting.IMonitorAutoscaleSettingPredictive
    {
        /// <summary>The predictive scale mode.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#scale_mode MonitorAutoscaleSetting#scale_mode}
        /// </remarks>
        [JsiiProperty(name: "scaleMode", typeJson: "{\"primitive\":\"string\"}")]
        public string ScaleMode
        {
            get;
            set;
        }

        /// <summary>The amount of time by which instances are launched in advance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#look_ahead_time MonitorAutoscaleSetting#look_ahead_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "lookAheadTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LookAheadTime
        {
            get;
            set;
        }
    }
}
