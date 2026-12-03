using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.IotSecurityDeviceGroup
{
    [JsiiInterface(nativeType: typeof(IIotSecurityDeviceGroupAllowRule), fullyQualifiedName: "azurerm.iotSecurityDeviceGroup.IotSecurityDeviceGroupAllowRule")]
    public interface IIotSecurityDeviceGroupAllowRule
    {
        /// <summary>Which IP is not allowed to be connected to in current device group for inbound connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#connection_from_ips_not_allowed IotSecurityDeviceGroup#connection_from_ips_not_allowed}
        /// </remarks>
        [JsiiProperty(name: "connectionFromIpsNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ConnectionFromIpsNotAllowed
        {
            get
            {
                return null;
            }
        }

        /// <summary>Which IP is not allowed to be connected to in current device group for outbound connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#connection_to_ips_not_allowed IotSecurityDeviceGroup#connection_to_ips_not_allowed}
        /// </remarks>
        [JsiiProperty(name: "connectionToIpsNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ConnectionToIpsNotAllowed
        {
            get
            {
                return null;
            }
        }

        /// <summary>Which local user is not allowed to login in current device group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#local_users_not_allowed IotSecurityDeviceGroup#local_users_not_allowed}
        /// </remarks>
        [JsiiProperty(name: "localUsersNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? LocalUsersNotAllowed
        {
            get
            {
                return null;
            }
        }

        /// <summary>Which process is not allowed to be executed in current device group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#processes_not_allowed IotSecurityDeviceGroup#processes_not_allowed}
        /// </remarks>
        [JsiiProperty(name: "processesNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ProcessesNotAllowed
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IIotSecurityDeviceGroupAllowRule), fullyQualifiedName: "azurerm.iotSecurityDeviceGroup.IotSecurityDeviceGroupAllowRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.IotSecurityDeviceGroup.IIotSecurityDeviceGroupAllowRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Which IP is not allowed to be connected to in current device group for inbound connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#connection_from_ips_not_allowed IotSecurityDeviceGroup#connection_from_ips_not_allowed}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connectionFromIpsNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ConnectionFromIpsNotAllowed
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Which IP is not allowed to be connected to in current device group for outbound connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#connection_to_ips_not_allowed IotSecurityDeviceGroup#connection_to_ips_not_allowed}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connectionToIpsNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ConnectionToIpsNotAllowed
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Which local user is not allowed to login in current device group.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#local_users_not_allowed IotSecurityDeviceGroup#local_users_not_allowed}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "localUsersNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? LocalUsersNotAllowed
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Which process is not allowed to be executed in current device group.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_device_group#processes_not_allowed IotSecurityDeviceGroup#processes_not_allowed}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "processesNotAllowed", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ProcessesNotAllowed
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
