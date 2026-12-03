using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorAutoscaleSetting
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorAutoscaleSetting.MonitorAutoscaleSettingProfileCapacity")]
    public class MonitorAutoscaleSettingProfileCapacity : azurerm.MonitorAutoscaleSetting.IMonitorAutoscaleSettingProfileCapacity
    {
        /// <summary>The number of instances that are available for scaling if metrics are not available for evaluation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#default MonitorAutoscaleSetting#default}
        /// </remarks>
        [JsiiProperty(name: "default", typeJson: "{\"primitive\":\"number\"}")]
        public double Default
        {
            get;
            set;
        }

        /// <summary>The maximum number of instances for this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#maximum MonitorAutoscaleSetting#maximum}
        /// </remarks>
        [JsiiProperty(name: "maximum", typeJson: "{\"primitive\":\"number\"}")]
        public double Maximum
        {
            get;
            set;
        }

        /// <summary>The minimum number of instances for this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#minimum MonitorAutoscaleSetting#minimum}
        /// </remarks>
        [JsiiProperty(name: "minimum", typeJson: "{\"primitive\":\"number\"}")]
        public double Minimum
        {
            get;
            set;
        }
    }
}
