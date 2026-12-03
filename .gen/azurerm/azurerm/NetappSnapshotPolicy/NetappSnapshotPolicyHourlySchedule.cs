using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappSnapshotPolicy
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.netappSnapshotPolicy.NetappSnapshotPolicyHourlySchedule")]
    public class NetappSnapshotPolicyHourlySchedule : azurerm.NetappSnapshotPolicy.INetappSnapshotPolicyHourlySchedule
    {
        /// <summary>Minute of the hour that the snapshots will be created, valid range is from 0 to 59.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#minute NetappSnapshotPolicy#minute}
        /// </remarks>
        [JsiiProperty(name: "minute", typeJson: "{\"primitive\":\"number\"}")]
        public double Minute
        {
            get;
            set;
        }

        /// <summary>How many hourly snapshots to keep, valid range is from 0 to 255.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_snapshot_policy#snapshots_to_keep NetappSnapshotPolicy#snapshots_to_keep}
        /// </remarks>
        [JsiiProperty(name: "snapshotsToKeep", typeJson: "{\"primitive\":\"number\"}")]
        public double SnapshotsToKeep
        {
            get;
            set;
        }
    }
}
