using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SignalrService
{
    [JsiiInterface(nativeType: typeof(ISignalrServiceUpstreamEndpoint), fullyQualifiedName: "azurerm.signalrService.SignalrServiceUpstreamEndpoint")]
    public interface ISignalrServiceUpstreamEndpoint
    {
        /// <summary>The categories to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#category_pattern SignalrService#category_pattern}
        /// </remarks>
        [JsiiProperty(name: "categoryPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] CategoryPattern
        {
            get;
        }

        /// <summary>The events to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#event_pattern SignalrService#event_pattern}
        /// </remarks>
        [JsiiProperty(name: "eventPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] EventPattern
        {
            get;
        }

        /// <summary>The hubs to match on, or `*` for all.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#hub_pattern SignalrService#hub_pattern}
        /// </remarks>
        [JsiiProperty(name: "hubPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] HubPattern
        {
            get;
        }

        /// <summary>The upstream URL Template. This can be a URL or a template such as `http://host.com/{hub}/api/{category}/{event}`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#url_template SignalrService#url_template}
        /// </remarks>
        [JsiiProperty(name: "urlTemplate", typeJson: "{\"primitive\":\"string\"}")]
        string UrlTemplate
        {
            get;
        }

        /// <summary>The Managed Identity IDs to be assigned to this signalR upstream setting by using resource UUID as both system assigned and User Assigned Identity is supported.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#user_assigned_identity_id SignalrService#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserAssignedIdentityId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISignalrServiceUpstreamEndpoint), fullyQualifiedName: "azurerm.signalrService.SignalrServiceUpstreamEndpoint")]
        internal sealed class _Proxy : DeputyBase, azurerm.SignalrService.ISignalrServiceUpstreamEndpoint
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The categories to match on, or `*` for all.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#category_pattern SignalrService#category_pattern}
            /// </remarks>
            [JsiiProperty(name: "categoryPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] CategoryPattern
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The events to match on, or `*` for all.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#event_pattern SignalrService#event_pattern}
            /// </remarks>
            [JsiiProperty(name: "eventPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] EventPattern
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The hubs to match on, or `*` for all.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#hub_pattern SignalrService#hub_pattern}
            /// </remarks>
            [JsiiProperty(name: "hubPattern", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] HubPattern
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The upstream URL Template. This can be a URL or a template such as `http://host.com/{hub}/api/{category}/{event}`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#url_template SignalrService#url_template}
            /// </remarks>
            [JsiiProperty(name: "urlTemplate", typeJson: "{\"primitive\":\"string\"}")]
            public string UrlTemplate
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Managed Identity IDs to be assigned to this signalR upstream setting by using resource UUID as both system assigned and User Assigned Identity is supported.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#user_assigned_identity_id SignalrService#user_assigned_identity_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserAssignedIdentityId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
