using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkConnectionMonitor
{
    [JsiiInterface(nativeType: typeof(INetworkConnectionMonitorTestConfigurationSuccessThreshold), fullyQualifiedName: "azurerm.networkConnectionMonitor.NetworkConnectionMonitorTestConfigurationSuccessThreshold")]
    public interface INetworkConnectionMonitorTestConfigurationSuccessThreshold
    {
        /// <summary>The maximum percentage of failed checks permitted for a test to be successful.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#checks_failed_percent NetworkConnectionMonitor#checks_failed_percent}
        /// </remarks>
        [JsiiProperty(name: "checksFailedPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ChecksFailedPercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum round-trip time in milliseconds permitted for a test to be successful.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#round_trip_time_ms NetworkConnectionMonitor#round_trip_time_ms}
        /// </remarks>
        [JsiiProperty(name: "roundTripTimeMs", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RoundTripTimeMs
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(INetworkConnectionMonitorTestConfigurationSuccessThreshold), fullyQualifiedName: "azurerm.networkConnectionMonitor.NetworkConnectionMonitorTestConfigurationSuccessThreshold")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetworkConnectionMonitor.INetworkConnectionMonitorTestConfigurationSuccessThreshold
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The maximum percentage of failed checks permitted for a test to be successful.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#checks_failed_percent NetworkConnectionMonitor#checks_failed_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "checksFailedPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ChecksFailedPercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum round-trip time in milliseconds permitted for a test to be successful.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#round_trip_time_ms NetworkConnectionMonitor#round_trip_time_ms}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "roundTripTimeMs", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RoundTripTimeMs
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
