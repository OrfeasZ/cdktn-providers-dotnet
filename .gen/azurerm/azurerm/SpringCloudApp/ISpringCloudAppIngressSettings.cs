using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudApp
{
    [JsiiInterface(nativeType: typeof(ISpringCloudAppIngressSettings), fullyQualifiedName: "azurerm.springCloudApp.SpringCloudAppIngressSettings")]
    public interface ISpringCloudAppIngressSettings
    {
        /// <summary>How ingress should communicate with this app backend service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#backend_protocol SpringCloudApp#backend_protocol}
        /// </remarks>
        [JsiiProperty(name: "backendProtocol", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BackendProtocol
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ingress read time out in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#read_timeout_in_seconds SpringCloudApp#read_timeout_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "readTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ReadTimeoutInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ingress send time out in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#send_timeout_in_seconds SpringCloudApp#send_timeout_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "sendTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SendTimeoutInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of the affinity, set this to `Cookie` to enable session affinity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_affinity SpringCloudApp#session_affinity}
        /// </remarks>
        [JsiiProperty(name: "sessionAffinity", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SessionAffinity
        {
            get
            {
                return null;
            }
        }

        /// <summary>The time in seconds until the cookie expires.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_cookie_max_age SpringCloudApp#session_cookie_max_age}
        /// </remarks>
        [JsiiProperty(name: "sessionCookieMaxAge", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SessionCookieMaxAge
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISpringCloudAppIngressSettings), fullyQualifiedName: "azurerm.springCloudApp.SpringCloudAppIngressSettings")]
        internal sealed class _Proxy : DeputyBase, azurerm.SpringCloudApp.ISpringCloudAppIngressSettings
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>How ingress should communicate with this app backend service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#backend_protocol SpringCloudApp#backend_protocol}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "backendProtocol", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BackendProtocol
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ingress read time out in seconds.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#read_timeout_in_seconds SpringCloudApp#read_timeout_in_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "readTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ReadTimeoutInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The ingress send time out in seconds.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#send_timeout_in_seconds SpringCloudApp#send_timeout_in_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sendTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SendTimeoutInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The type of the affinity, set this to `Cookie` to enable session affinity.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_affinity SpringCloudApp#session_affinity}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sessionAffinity", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SessionAffinity
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The time in seconds until the cookie expires.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_cookie_max_age SpringCloudApp#session_cookie_max_age}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sessionCookieMaxAge", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SessionCookieMaxAge
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
