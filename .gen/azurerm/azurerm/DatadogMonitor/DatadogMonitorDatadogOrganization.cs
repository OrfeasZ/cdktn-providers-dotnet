using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DatadogMonitor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.datadogMonitor.DatadogMonitorDatadogOrganization")]
    public class DatadogMonitorDatadogOrganization : azurerm.DatadogMonitor.IDatadogMonitorDatadogOrganization
    {
        /// <summary>API key associated to the Datadog organization.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#api_key DatadogMonitor#api_key}
        /// </remarks>
        [JsiiProperty(name: "apiKey", typeJson: "{\"primitive\":\"string\"}")]
        public string ApiKey
        {
            get;
            set;
        }

        /// <summary>Application key associated to the Datadog organization.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#application_key DatadogMonitor#application_key}
        /// </remarks>
        [JsiiProperty(name: "applicationKey", typeJson: "{\"primitive\":\"string\"}")]
        public string ApplicationKey
        {
            get;
            set;
        }

        /// <summary>The ID of the enterprise_app.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#enterprise_app_id DatadogMonitor#enterprise_app_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "enterpriseAppId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EnterpriseAppId
        {
            get;
            set;
        }

        /// <summary>The auth code used to linking to an existing Datadog organization.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#linking_auth_code DatadogMonitor#linking_auth_code}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "linkingAuthCode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LinkingAuthCode
        {
            get;
            set;
        }

        /// <summary>The ID of the linking_client.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#linking_client_id DatadogMonitor#linking_client_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "linkingClientId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LinkingClientId
        {
            get;
            set;
        }

        /// <summary>The redirect URI for linking.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/datadog_monitor#redirect_uri DatadogMonitor#redirect_uri}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "redirectUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RedirectUri
        {
            get;
            set;
        }
    }
}
