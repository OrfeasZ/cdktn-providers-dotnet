using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.WebPubsubHub
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.webPubsubHub.WebPubsubHubEventHandlerAuth")]
    public class WebPubsubHubEventHandlerAuth : azurerm.WebPubsubHub.IWebPubsubHubEventHandlerAuth
    {
        /// <summary>The identity ID of the target resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/web_pubsub_hub#managed_identity_id WebPubsubHub#managed_identity_id}
        /// </remarks>
        [JsiiProperty(name: "managedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
        public string ManagedIdentityId
        {
            get;
            set;
        }
    }
}
