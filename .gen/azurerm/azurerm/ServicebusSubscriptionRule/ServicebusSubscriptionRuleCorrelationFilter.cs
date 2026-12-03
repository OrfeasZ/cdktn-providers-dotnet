using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServicebusSubscriptionRule
{
    [JsiiByValue(fqn: "azurerm.servicebusSubscriptionRule.ServicebusSubscriptionRuleCorrelationFilter")]
    public class ServicebusSubscriptionRuleCorrelationFilter : azurerm.ServicebusSubscriptionRule.IServicebusSubscriptionRuleCorrelationFilter
    {
        /// <summary>Content type of the message.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#content_type ServicebusSubscriptionRule#content_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "contentType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ContentType
        {
            get;
            set;
        }

        /// <summary>Identifier of the correlation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#correlation_id ServicebusSubscriptionRule#correlation_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "correlationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CorrelationId
        {
            get;
            set;
        }

        /// <summary>Application specific label.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#label ServicebusSubscriptionRule#label}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "label", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Label
        {
            get;
            set;
        }

        /// <summary>Identifier of the message.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#message_id ServicebusSubscriptionRule#message_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "messageId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MessageId
        {
            get;
            set;
        }

        /// <summary>A list of user defined properties to be included in the filter. Specified as a map of name/value pairs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#properties ServicebusSubscriptionRule#properties}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "properties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Properties
        {
            get;
            set;
        }

        /// <summary>Address of the queue to reply to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#reply_to ServicebusSubscriptionRule#reply_to}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "replyTo", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ReplyTo
        {
            get;
            set;
        }

        /// <summary>Session identifier to reply to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#reply_to_session_id ServicebusSubscriptionRule#reply_to_session_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "replyToSessionId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ReplyToSessionId
        {
            get;
            set;
        }

        /// <summary>Session identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#session_id ServicebusSubscriptionRule#session_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sessionId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SessionId
        {
            get;
            set;
        }

        /// <summary>Address to send to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/servicebus_subscription_rule#to ServicebusSubscriptionRule#to}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "to", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? To
        {
            get;
            set;
        }
    }
}
