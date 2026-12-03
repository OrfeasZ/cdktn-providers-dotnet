using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActionGroup
{
    [JsiiInterface(nativeType: typeof(IMonitorActionGroupWebhookReceiverAadAuth), fullyQualifiedName: "azurerm.monitorActionGroup.MonitorActionGroupWebhookReceiverAadAuth")]
    public interface IMonitorActionGroupWebhookReceiverAadAuth
    {
        /// <summary>The webhook application object ID for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#object_id MonitorActionGroup#object_id}
        /// </remarks>
        [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}")]
        string ObjectId
        {
            get;
        }

        /// <summary>The identifier URI for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#identifier_uri MonitorActionGroup#identifier_uri}
        /// </remarks>
        [JsiiProperty(name: "identifierUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? IdentifierUri
        {
            get
            {
                return null;
            }
        }

        /// <summary>The tenant ID for AAD auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#tenant_id MonitorActionGroup#tenant_id}
        /// </remarks>
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TenantId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorActionGroupWebhookReceiverAadAuth), fullyQualifiedName: "azurerm.monitorActionGroup.MonitorActionGroupWebhookReceiverAadAuth")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorActionGroup.IMonitorActionGroupWebhookReceiverAadAuth
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The webhook application object ID for AAD auth.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#object_id MonitorActionGroup#object_id}
            /// </remarks>
            [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}")]
            public string ObjectId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The identifier URI for AAD auth.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#identifier_uri MonitorActionGroup#identifier_uri}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "identifierUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? IdentifierUri
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The tenant ID for AAD auth.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#tenant_id MonitorActionGroup#tenant_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TenantId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
