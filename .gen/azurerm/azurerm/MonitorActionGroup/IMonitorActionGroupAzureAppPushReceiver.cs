using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActionGroup
{
    [JsiiInterface(nativeType: typeof(IMonitorActionGroupAzureAppPushReceiver), fullyQualifiedName: "azurerm.monitorActionGroup.MonitorActionGroupAzureAppPushReceiver")]
    public interface IMonitorActionGroupAzureAppPushReceiver
    {
        /// <summary>The email address of the user signed into the mobile app who will receive push notifications from this receiver.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#email_address MonitorActionGroup#email_address}
        /// </remarks>
        [JsiiProperty(name: "emailAddress", typeJson: "{\"primitive\":\"string\"}")]
        string EmailAddress
        {
            get;
        }

        /// <summary>The name of the Azure app push receiver.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#name MonitorActionGroup#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMonitorActionGroupAzureAppPushReceiver), fullyQualifiedName: "azurerm.monitorActionGroup.MonitorActionGroupAzureAppPushReceiver")]
        internal sealed class _Proxy : DeputyBase, azurerm.MonitorActionGroup.IMonitorActionGroupAzureAppPushReceiver
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The email address of the user signed into the mobile app who will receive push notifications from this receiver.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#email_address MonitorActionGroup#email_address}
            /// </remarks>
            [JsiiProperty(name: "emailAddress", typeJson: "{\"primitive\":\"string\"}")]
            public string EmailAddress
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the Azure app push receiver.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#name MonitorActionGroup#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
