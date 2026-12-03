using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WebPubsubHub
{
    [JsiiInterface(nativeType: typeof(IWebPubsubHubEventHandlerAuth), fullyQualifiedName: "azurerm.webPubsubHub.WebPubsubHubEventHandlerAuth")]
    public interface IWebPubsubHubEventHandlerAuth
    {
        /// <summary>The identity ID of the target resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#managed_identity_id WebPubsubHub#managed_identity_id}
        /// </remarks>
        [JsiiProperty(name: "managedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
        string ManagedIdentityId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IWebPubsubHubEventHandlerAuth), fullyQualifiedName: "azurerm.webPubsubHub.WebPubsubHubEventHandlerAuth")]
        internal sealed class _Proxy : DeputyBase, azurerm.WebPubsubHub.IWebPubsubHubEventHandlerAuth
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The identity ID of the target resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#managed_identity_id WebPubsubHub#managed_identity_id}
            /// </remarks>
            [JsiiProperty(name: "managedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
            public string ManagedIdentityId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
