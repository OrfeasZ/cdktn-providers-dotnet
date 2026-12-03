using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkConnectionMonitor
{
    [JsiiByValue(fqn: "azurerm.networkConnectionMonitor.NetworkConnectionMonitorTestConfigurationSuccessThreshold")]
    public class NetworkConnectionMonitorTestConfigurationSuccessThreshold : azurerm.NetworkConnectionMonitor.INetworkConnectionMonitorTestConfigurationSuccessThreshold
    {
        /// <summary>The maximum percentage of failed checks permitted for a test to be successful.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#checks_failed_percent NetworkConnectionMonitor#checks_failed_percent}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "checksFailedPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ChecksFailedPercent
        {
            get;
            set;
        }

        /// <summary>The maximum round-trip time in milliseconds permitted for a test to be successful.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_connection_monitor#round_trip_time_ms NetworkConnectionMonitor#round_trip_time_ms}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "roundTripTimeMs", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RoundTripTimeMs
        {
            get;
            set;
        }
    }
}
