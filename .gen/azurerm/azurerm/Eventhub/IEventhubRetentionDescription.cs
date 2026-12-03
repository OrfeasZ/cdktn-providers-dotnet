using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Eventhub
{
    [JsiiInterface(nativeType: typeof(IEventhubRetentionDescription), fullyQualifiedName: "azurerm.eventhub.EventhubRetentionDescription")]
    public interface IEventhubRetentionDescription
    {
        /// <summary>The Cleanup Policy for the EventHub.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#cleanup_policy Eventhub#cleanup_policy}
        /// </remarks>
        [JsiiProperty(name: "cleanupPolicy", typeJson: "{\"primitive\":\"string\"}")]
        string CleanupPolicy
        {
            get;
        }

        /// <summary>The number of hours to retain the events for this Event Hub.</summary>
        /// <remarks>
        /// The value is only used when <c>cleanup_policy</c> is <c>Delete</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#retention_time_in_hours Eventhub#retention_time_in_hours}
        /// </remarks>
        [JsiiProperty(name: "retentionTimeInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RetentionTimeInHours
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of hours to retain the tombstones markers of a compacted Event Hub.</summary>
        /// <remarks>
        /// The value is only used when <c>cleanup_policy</c> is <c>Compact</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#tombstone_retention_time_in_hours Eventhub#tombstone_retention_time_in_hours}
        /// </remarks>
        [JsiiProperty(name: "tombstoneRetentionTimeInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TombstoneRetentionTimeInHours
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IEventhubRetentionDescription), fullyQualifiedName: "azurerm.eventhub.EventhubRetentionDescription")]
        internal sealed class _Proxy : DeputyBase, azurerm.Eventhub.IEventhubRetentionDescription
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Cleanup Policy for the EventHub.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#cleanup_policy Eventhub#cleanup_policy}
            /// </remarks>
            [JsiiProperty(name: "cleanupPolicy", typeJson: "{\"primitive\":\"string\"}")]
            public string CleanupPolicy
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<double?>();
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
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
