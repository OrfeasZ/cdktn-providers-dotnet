using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WebPubsubHub
{
    [JsiiInterface(nativeType: typeof(IWebPubsubHubEventHandler), fullyQualifiedName: "azurerm.webPubsubHub.WebPubsubHubEventHandler")]
    public interface IWebPubsubHubEventHandler
    {
        /// <summary>The Event Handler URL Template.</summary>
        /// <remarks>
        /// Two predefined parameters <c>{hub}</c> and <c>{event}</c> are available to use in the template. The value of the EventHandler URL is dynamically calculated when the client request comes in. Example: <c>http://example.com/api/{hub}/{event}</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#url_template WebPubsubHub#url_template}
        /// </remarks>
        [JsiiProperty(name: "urlTemplate", typeJson: "{\"primitive\":\"string\"}")]
        string UrlTemplate
        {
            get;
        }

        /// <summary>auth block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#auth WebPubsubHub#auth}
        /// </remarks>
        [JsiiProperty(name: "auth", typeJson: "{\"fqn\":\"azurerm.webPubsubHub.WebPubsubHubEventHandlerAuth\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.WebPubsubHub.IWebPubsubHubEventHandlerAuth? Auth
        {
            get
            {
                return null;
            }
        }

        /// <summary>The list of system events.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#system_events WebPubsubHub#system_events}
        /// </remarks>
        [JsiiProperty(name: "systemEvents", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? SystemEvents
        {
            get
            {
                return null;
            }
        }

        /// <summary>The matching event names.</summary>
        /// <remarks>
        /// There are 3 kinds of patterns supported: * <c>*</c> matches any event name * <c>,</c> Combine multiple events with <c>,</c> for example <c>event1,event2</c>, it matches event <c>event1</c> and <c>event2</c> * The single event name, for example <c>event1</c>, it matches <c>event1</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#user_event_pattern WebPubsubHub#user_event_pattern}
        /// </remarks>
        [JsiiProperty(name: "userEventPattern", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserEventPattern
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IWebPubsubHubEventHandler), fullyQualifiedName: "azurerm.webPubsubHub.WebPubsubHubEventHandler")]
        internal sealed class _Proxy : DeputyBase, azurerm.WebPubsubHub.IWebPubsubHubEventHandler
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Event Handler URL Template.</summary>
            /// <remarks>
            /// Two predefined parameters <c>{hub}</c> and <c>{event}</c> are available to use in the template. The value of the EventHandler URL is dynamically calculated when the client request comes in. Example: <c>http://example.com/api/{hub}/{event}</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#url_template WebPubsubHub#url_template}
            /// </remarks>
            [JsiiProperty(name: "urlTemplate", typeJson: "{\"primitive\":\"string\"}")]
            public string UrlTemplate
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>auth block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#auth WebPubsubHub#auth}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "auth", typeJson: "{\"fqn\":\"azurerm.webPubsubHub.WebPubsubHubEventHandlerAuth\"}", isOptional: true)]
            public azurerm.WebPubsubHub.IWebPubsubHubEventHandlerAuth? Auth
            {
                get => GetInstanceProperty<azurerm.WebPubsubHub.IWebPubsubHubEventHandlerAuth?>();
            }

            /// <summary>The list of system events.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#system_events WebPubsubHub#system_events}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "systemEvents", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? SystemEvents
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The matching event names.</summary>
            /// <remarks>
            /// There are 3 kinds of patterns supported: * <c>*</c> matches any event name * <c>,</c> Combine multiple events with <c>,</c> for example <c>event1,event2</c>, it matches event <c>event1</c> and <c>event2</c> * The single event name, for example <c>event1</c>, it matches <c>event1</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#user_event_pattern WebPubsubHub#user_event_pattern}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userEventPattern", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserEventPattern
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
