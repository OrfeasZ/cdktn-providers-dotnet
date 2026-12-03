using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Eventhub
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.eventhub.EventhubRetentionDescription")]
    public class EventhubRetentionDescription : azurerm.Eventhub.IEventhubRetentionDescription
    {
        /// <summary>The Cleanup Policy for the EventHub.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#cleanup_policy Eventhub#cleanup_policy}
        /// </remarks>
        [JsiiProperty(name: "cleanupPolicy", typeJson: "{\"primitive\":\"string\"}")]
        public string CleanupPolicy
        {
            get;
            set;
        }

        /// <summary>The number of hours to retain the events for this Event Hub.</summary>
        /// <remarks>
        /// The value is only used when <c>cleanup_policy</c> is <c>Delete</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#retention_time_in_hours Eventhub#retention_time_in_hours}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "retentionTimeInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RetentionTimeInHours
        {
            get;
            set;
        }

        /// <summary>The number of hours to retain the tombstones markers of a compacted Event Hub.</summary>
        /// <remarks>
        /// The value is only used when <c>cleanup_policy</c> is <c>Compact</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#tombstone_retention_time_in_hours Eventhub#tombstone_retention_time_in_hours}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tombstoneRetentionTimeInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TombstoneRetentionTimeInHours
        {
            get;
            set;
        }
    }
}
