using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SignalrService
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.signalrService.SignalrServiceUpstreamEndpoint")]
    public class SignalrServiceUpstreamEndpoint : azurerm.SignalrService.ISignalrServiceUpstreamEndpoint
    {
        /// <summary>The categories to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#category_pattern SignalrService#category_pattern}
        /// </remarks>
        [JsiiProperty(name: "categoryPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] CategoryPattern
        {
            get;
            set;
        }

        /// <summary>The events to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#event_pattern SignalrService#event_pattern}
        /// </remarks>
        [JsiiProperty(name: "eventPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] EventPattern
        {
            get;
            set;
        }

        /// <summary>The hubs to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#hub_pattern SignalrService#hub_pattern}
        /// </remarks>
        [JsiiProperty(name: "hubPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] HubPattern
        {
            get;
            set;
        }

        /// <summary>The upstream URL Template. This can be a URL or a template such as `http://host.com/{hub}/api/{category}/{event}`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#url_template SignalrService#url_template}
        /// </remarks>
        [JsiiProperty(name: "urlTemplate", typeJson: "{\"primitive\":\"string\"}")]
        public string UrlTemplate
        {
            get;
            set;
        }

        /// <summary>The Managed Identity IDs to be assigned to this signalR upstream setting by using resource UUID as both system assigned and User Assigned Identity is supported.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#user_assigned_identity_id SignalrService#user_assigned_identity_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UserAssignedIdentityId
        {
            get;
            set;
        }
    }
}
