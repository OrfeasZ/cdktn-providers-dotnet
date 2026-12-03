using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudApp
{
    [JsiiByValue(fqn: "azurerm.springCloudApp.SpringCloudAppIngressSettings")]
    public class SpringCloudAppIngressSettings : azurerm.SpringCloudApp.ISpringCloudAppIngressSettings
    {
        /// <summary>How ingress should communicate with this app backend service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#backend_protocol SpringCloudApp#backend_protocol}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "backendProtocol", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BackendProtocol
        {
            get;
            set;
        }

        /// <summary>The ingress read time out in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#read_timeout_in_seconds SpringCloudApp#read_timeout_in_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "readTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ReadTimeoutInSeconds
        {
            get;
            set;
        }

        /// <summary>The ingress send time out in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#send_timeout_in_seconds SpringCloudApp#send_timeout_in_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sendTimeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SendTimeoutInSeconds
        {
            get;
            set;
        }

        /// <summary>The type of the affinity, set this to `Cookie` to enable session affinity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_affinity SpringCloudApp#session_affinity}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sessionAffinity", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SessionAffinity
        {
            get;
            set;
        }

        /// <summary>The time in seconds until the cookie expires.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#session_cookie_max_age SpringCloudApp#session_cookie_max_age}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sessionCookieMaxAge", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SessionCookieMaxAge
        {
            get;
            set;
        }
    }
}
