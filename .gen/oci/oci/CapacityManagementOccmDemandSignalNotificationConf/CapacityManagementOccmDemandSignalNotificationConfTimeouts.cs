using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.CapacityManagementOccmDemandSignalNotificationConf
{
    [JsiiByValue(fqn: "oci.capacityManagementOccmDemandSignalNotificationConf.CapacityManagementOccmDemandSignalNotificationConfTimeouts")]
    public class CapacityManagementOccmDemandSignalNotificationConfTimeouts : oci.CapacityManagementOccmDemandSignalNotificationConf.ICapacityManagementOccmDemandSignalNotificationConfTimeouts
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/capacity_management_occm_demand_signal_notification_conf#create CapacityManagementOccmDemandSignalNotificationConf#create}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "create", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Create
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/capacity_management_occm_demand_signal_notification_conf#delete CapacityManagementOccmDemandSignalNotificationConf#delete}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "delete", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Delete
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/capacity_management_occm_demand_signal_notification_conf#update CapacityManagementOccmDemandSignalNotificationConf#update}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "update", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Update
        {
            get;
            set;
        }
    }
}
