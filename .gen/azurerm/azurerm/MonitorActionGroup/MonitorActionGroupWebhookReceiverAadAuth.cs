using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActionGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorActionGroup.MonitorActionGroupWebhookReceiverAadAuth")]
    public class MonitorActionGroupWebhookReceiverAadAuth : azurerm.MonitorActionGroup.IMonitorActionGroupWebhookReceiverAadAuth
    {
        /// <summary>The webhook application object ID for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#object_id MonitorActionGroup#object_id}
        /// </remarks>
        [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}")]
        public string ObjectId
        {
            get;
            set;
        }

        /// <summary>The identifier URI for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#identifier_uri MonitorActionGroup#identifier_uri}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "identifierUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? IdentifierUri
        {
            get;
            set;
        }

        /// <summary>The tenant ID for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#tenant_id MonitorActionGroup#tenant_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TenantId
        {
            get;
            set;
        }
    }
}
