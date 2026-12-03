using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorAutoscaleSetting
{
    [JsiiInterface(nativeType: typeof(IMonitorAutoscaleSettingProfileCapacity), fullyQualifiedName: "azurerm.monitorAutoscaleSetting.MonitorAutoscaleSettingProfileCapacity")]
    public interface IMonitorAutoscaleSettingProfileCapacity
    {
        /// <summary>The number of instances that are available for scaling if metrics are not available for evaluation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#default MonitorAutoscaleSetting#default}
        /// </remarks>
        [JsiiProperty(name: "default", typeJson: "{\"primitive\":\"number\"}")]
        double Default
        {
            get;
        }

        /// <summary>The maximum number of instances for this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#maximum MonitorAutoscaleSetting#maximum}
        /// </remarks>
        [JsiiProperty(name: "maximum", typeJson: "{\"primitive\":\"number\"}")]
        double Maximum
        {
            get;
        }

        /// <summary>The minimum number of instances for this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#minimum MonitorAutoscaleSetting#minimum}
        /// </remarks>
        [JsiiProperty(name: "minimum", typeJson: "{\"primitive\":\"number\"}")]
        double Minimum
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorAutoscaleSettingProfileCapacity), fullyQualifiedName: "azurerm.monitorAutoscaleSetting.MonitorAutoscaleSettingProfileCapacity")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorAutoscaleSetting.IMonitorAutoscaleSettingProfileCapacity
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of instances that are available for scaling if metrics are not available for evaluation.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#default MonitorAutoscaleSetting#default}
            /// </remarks>
            [JsiiProperty(name: "default", typeJson: "{\"primitive\":\"number\"}")]
            public double Default
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The maximum number of instances for this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#maximum MonitorAutoscaleSetting#maximum}
            /// </remarks>
            [JsiiProperty(name: "maximum", typeJson: "{\"primitive\":\"number\"}")]
            public double Maximum
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The minimum number of instances for this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_autoscale_setting#minimum MonitorAutoscaleSetting#minimum}
            /// </remarks>
            [JsiiProperty(name: "minimum", typeJson: "{\"primitive\":\"number\"}")]
            public double Minimum
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
