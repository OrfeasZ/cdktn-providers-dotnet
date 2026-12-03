using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappSnapshotPolicy
{
    [JsiiInterface(nativeType: typeof(INetappSnapshotPolicyWeeklySchedule), fullyQualifiedName: "azurerm.netappSnapshotPolicy.NetappSnapshotPolicyWeeklySchedule")]
    public interface INetappSnapshotPolicyWeeklySchedule
    {
        /// <summary>List of the week days using English names when the snapshots will be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#days_of_week NetappSnapshotPolicy#days_of_week}
        /// </remarks>
        [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] DaysOfWeek
        {
            get;
        }

        /// <summary>Hour of the day that the snapshots will be created, valid range is from 0 to 23.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#hour NetappSnapshotPolicy#hour}
        /// </remarks>
        [JsiiProperty(name: "hour", typeJson: "{\"primitive\":\"number\"}")]
        double Hour
        {
            get;
        }

        /// <summary>Minute of the hour that the snapshots will be created, valid range is from 0 to 59.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#minute NetappSnapshotPolicy#minute}
        /// </remarks>
        [JsiiProperty(name: "minute", typeJson: "{\"primitive\":\"number\"}")]
        double Minute
        {
            get;
        }

        /// <summary>How many hourly snapshots to keep, valid range is from 0 to 255.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#snapshots_to_keep NetappSnapshotPolicy#snapshots_to_keep}
        /// </remarks>
        [JsiiProperty(name: "snapshotsToKeep", typeJson: "{\"primitive\":\"number\"}")]
        double SnapshotsToKeep
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetappSnapshotPolicyWeeklySchedule), fullyQualifiedName: "azurerm.netappSnapshotPolicy.NetappSnapshotPolicyWeeklySchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetappSnapshotPolicy.INetappSnapshotPolicyWeeklySchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>List of the week days using English names when the snapshots will be created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#days_of_week NetappSnapshotPolicy#days_of_week}
            /// </remarks>
            [JsiiProperty(name: "daysOfWeek", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] DaysOfWeek
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>Hour of the day that the snapshots will be created, valid range is from 0 to 23.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#hour NetappSnapshotPolicy#hour}
            /// </remarks>
            [JsiiProperty(name: "hour", typeJson: "{\"primitive\":\"number\"}")]
            public double Hour
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Minute of the hour that the snapshots will be created, valid range is from 0 to 59.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#minute NetappSnapshotPolicy#minute}
            /// </remarks>
            [JsiiProperty(name: "minute", typeJson: "{\"primitive\":\"number\"}")]
            public double Minute
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>How many hourly snapshots to keep, valid range is from 0 to 255.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#snapshots_to_keep NetappSnapshotPolicy#snapshots_to_keep}
            /// </remarks>
            [JsiiProperty(name: "snapshotsToKeep", typeJson: "{\"primitive\":\"number\"}")]
            public double SnapshotsToKeep
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
