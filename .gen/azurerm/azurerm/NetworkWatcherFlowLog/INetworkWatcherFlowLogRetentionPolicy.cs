using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkWatcherFlowLog
{
    [JsiiInterface(nativeType: typeof(INetworkWatcherFlowLogRetentionPolicy), fullyQualifiedName: "azurerm.networkWatcherFlowLog.NetworkWatcherFlowLogRetentionPolicy")]
    public interface INetworkWatcherFlowLogRetentionPolicy
    {
        /// <summary>The number of days to retain flow log records.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_watcher_flow_log#days NetworkWatcherFlowLog#days}
        /// </remarks>
        [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}")]
        double Days
        {
            get;
        }

        /// <summary>Boolean flag to enable/disable retention.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_watcher_flow_log#enabled NetworkWatcherFlowLog#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetworkWatcherFlowLogRetentionPolicy), fullyQualifiedName: "azurerm.networkWatcherFlowLog.NetworkWatcherFlowLogRetentionPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetworkWatcherFlowLog.INetworkWatcherFlowLogRetentionPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of days to retain flow log records.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_watcher_flow_log#days NetworkWatcherFlowLog#days}
            /// </remarks>
            [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}")]
            public double Days
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Boolean flag to enable/disable retention.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_watcher_flow_log#enabled NetworkWatcherFlowLog#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
