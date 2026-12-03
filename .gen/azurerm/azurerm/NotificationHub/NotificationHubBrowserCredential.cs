using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NotificationHub
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.notificationHub.NotificationHubBrowserCredential")]
    public class NotificationHubBrowserCredential : azurerm.NotificationHub.INotificationHubBrowserCredential
    {
        /// <summary>The subject name of web push.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#subject NotificationHub#subject}
        /// </remarks>
        [JsiiProperty(name: "subject", typeJson: "{\"primitive\":\"string\"}")]
        public string Subject
        {
            get;
            set;
        }

        /// <summary>The Voluntary Application Server Identification (VAPID) private key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#vapid_private_key NotificationHub#vapid_private_key}
        /// </remarks>
        [JsiiProperty(name: "vapidPrivateKey", typeJson: "{\"primitive\":\"string\"}")]
        public string VapidPrivateKey
        {
            get;
            set;
        }

        /// <summary>The Voluntary Application Server Identification (VAPID) public key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#vapid_public_key NotificationHub#vapid_public_key}
        /// </remarks>
        [JsiiProperty(name: "vapidPublicKey", typeJson: "{\"primitive\":\"string\"}")]
        public string VapidPublicKey
        {
            get;
            set;
        }
    }
}
