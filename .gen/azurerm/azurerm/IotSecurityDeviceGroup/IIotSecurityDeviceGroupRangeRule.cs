using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.IotSecurityDeviceGroup
{
    [JsiiInterface(nativeType: typeof(IIotSecurityDeviceGroupRangeRule), fullyQualifiedName: "azurerm.iotSecurityDeviceGroup.IotSecurityDeviceGroupRangeRule")]
    public interface IIotSecurityDeviceGroupRangeRule
    {
        /// <summary>The time range. Represented in ISO 8601 duration format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#duration IotSecurityDeviceGroup#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"string\"}")]
        string Duration
        {
            get;
        }

        /// <summary>The maximum threshold in the given time window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#max IotSecurityDeviceGroup#max}
        /// </remarks>
        [JsiiProperty(name: "max", typeJson: "{\"primitive\":\"number\"}")]
        double Max
        {
            get;
        }

        /// <summary>The minimum threshold in the given time window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#min IotSecurityDeviceGroup#min}
        /// </remarks>
        [JsiiProperty(name: "min", typeJson: "{\"primitive\":\"number\"}")]
        double Min
        {
            get;
        }

        /// <summary>The type of supported rule type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#type IotSecurityDeviceGroup#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IIotSecurityDeviceGroupRangeRule), fullyQualifiedName: "azurerm.iotSecurityDeviceGroup.IotSecurityDeviceGroupRangeRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.IotSecurityDeviceGroup.IIotSecurityDeviceGroupRangeRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The time range. Represented in ISO 8601 duration format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#duration IotSecurityDeviceGroup#duration}
            /// </remarks>
            [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"string\"}")]
            public string Duration
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The maximum threshold in the given time window.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#max IotSecurityDeviceGroup#max}
            /// </remarks>
            [JsiiProperty(name: "max", typeJson: "{\"primitive\":\"number\"}")]
            public double Max
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The minimum threshold in the given time window.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#min IotSecurityDeviceGroup#min}
            /// </remarks>
            [JsiiProperty(name: "min", typeJson: "{\"primitive\":\"number\"}")]
            public double Min
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The type of supported rule type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#type IotSecurityDeviceGroup#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
