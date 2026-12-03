using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NotificationHub
{
    [JsiiInterface(nativeType: typeof(INotificationHubApnsCredential), fullyQualifiedName: "azurerm.notificationHub.NotificationHubApnsCredential")]
    public interface INotificationHubApnsCredential
    {
        /// <summary>The Application Mode which defines which server the APNS Messages should be sent to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#application_mode NotificationHub#application_mode}
        /// </remarks>
        [JsiiProperty(name: "applicationMode", typeJson: "{\"primitive\":\"string\"}")]
        string ApplicationMode
        {
            get;
        }

        /// <summary>The Bundle ID of the iOS/macOS application to send push notifications for, such as `com.hashicorp.example`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#bundle_id NotificationHub#bundle_id}
        /// </remarks>
        [JsiiProperty(name: "bundleId", typeJson: "{\"primitive\":\"string\"}")]
        string BundleId
        {
            get;
        }

        /// <summary>The Apple Push Notifications Service (APNS) Key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#key_id NotificationHub#key_id}
        /// </remarks>
        [JsiiProperty(name: "keyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyId
        {
            get;
        }

        /// <summary>The ID of the team the Token belongs to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#team_id NotificationHub#team_id}
        /// </remarks>
        [JsiiProperty(name: "teamId", typeJson: "{\"primitive\":\"string\"}")]
        string TeamId
        {
            get;
        }

        /// <summary>The Push Token associated with the Apple Developer Account.</summary>
        /// <remarks>
        /// This is the contents of the <c>key</c> downloaded from <a href="https://developer.apple.com/account/ios/authkey/">the Apple Developer Portal</a> between the <c>-----BEGIN PRIVATE KEY-----</c> and <c>-----END PRIVATE KEY-----</c> blocks.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#token NotificationHub#token}
        /// </remarks>
        [JsiiProperty(name: "token", typeJson: "{\"primitive\":\"string\"}")]
        string Token
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INotificationHubApnsCredential), fullyQualifiedName: "azurerm.notificationHub.NotificationHubApnsCredential")]
        internal sealed class _Proxy : DeputyBase, azurerm.NotificationHub.INotificationHubApnsCredential
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Application Mode which defines which server the APNS Messages should be sent to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#application_mode NotificationHub#application_mode}
            /// </remarks>
            [JsiiProperty(name: "applicationMode", typeJson: "{\"primitive\":\"string\"}")]
            public string ApplicationMode
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Bundle ID of the iOS/macOS application to send push notifications for, such as `com.hashicorp.example`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#bundle_id NotificationHub#bundle_id}
            /// </remarks>
            [JsiiProperty(name: "bundleId", typeJson: "{\"primitive\":\"string\"}")]
            public string BundleId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Apple Push Notifications Service (APNS) Key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#key_id NotificationHub#key_id}
            /// </remarks>
            [JsiiProperty(name: "keyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the team the Token belongs to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#team_id NotificationHub#team_id}
            /// </remarks>
            [JsiiProperty(name: "teamId", typeJson: "{\"primitive\":\"string\"}")]
            public string TeamId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Push Token associated with the Apple Developer Account.</summary>
            /// <remarks>
            /// This is the contents of the <c>key</c> downloaded from <a href="https://developer.apple.com/account/ios/authkey/">the Apple Developer Portal</a> between the <c>-----BEGIN PRIVATE KEY-----</c> and <c>-----END PRIVATE KEY-----</c> blocks.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/notification_hub#token NotificationHub#token}
            /// </remarks>
            [JsiiProperty(name: "token", typeJson: "{\"primitive\":\"string\"}")]
            public string Token
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
