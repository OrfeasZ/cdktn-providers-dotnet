using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WebPubsubHub
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.webPubsubHub.WebPubsubHubEventListener")]
    public class WebPubsubHubEventListener : azurerm.WebPubsubHub.IWebPubsubHubEventListener
    {
        /// <summary>The Event Hub name to receive the events.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#eventhub_name WebPubsubHub#eventhub_name}
        /// </remarks>
        [JsiiProperty(name: "eventhubName", typeJson: "{\"primitive\":\"string\"}")]
        public string EventhubName
        {
            get;
            set;
        }

        /// <summary>The Event Hub namespace name to receive the events.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#eventhub_namespace_name WebPubsubHub#eventhub_namespace_name}
        /// </remarks>
        [JsiiProperty(name: "eventhubNamespaceName", typeJson: "{\"primitive\":\"string\"}")]
        public string EventhubNamespaceName
        {
            get;
            set;
        }

        /// <summary>The list of system events.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#system_event_name_filter WebPubsubHub#system_event_name_filter}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemEventNameFilter", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? SystemEventNameFilter
        {
            get;
            set;
        }

        /// <summary>The list of matching user event names. `["*"]` can be used to match all events.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#user_event_name_filter WebPubsubHub#user_event_name_filter}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "userEventNameFilter", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? UserEventNameFilter
        {
            get;
            set;
        }
    }
}
