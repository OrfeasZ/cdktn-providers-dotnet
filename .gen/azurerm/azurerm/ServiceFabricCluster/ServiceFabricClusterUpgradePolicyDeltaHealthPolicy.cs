using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiByValue(fqn: "azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyDeltaHealthPolicy")]
    public class ServiceFabricClusterUpgradePolicyDeltaHealthPolicy : azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyDeltaHealthPolicy
    {
        /// <summary>The maximum tolerated percentage of delta unhealthy applications that can have aggregated health states of error.</summary>
        /// <remarks>
        /// If the current unhealthy applications do not respect the percentage relative to the state at the beginning of the upgrade, the cluster is unhealthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_delta_unhealthy_applications_percent ServiceFabricCluster#max_delta_unhealthy_applications_percent}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxDeltaUnhealthyApplicationsPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxDeltaUnhealthyApplicationsPercent
        {
            get;
            set;
        }

        /// <summary>The maximum tolerated percentage of delta unhealthy nodes that can have aggregated health states of error.</summary>
        /// <remarks>
        /// If the current unhealthy nodes do not respect the percentage relative to the state at the beginning of the upgrade, the cluster is unhealthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_delta_unhealthy_nodes_percent ServiceFabricCluster#max_delta_unhealthy_nodes_percent}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxDeltaUnhealthyNodesPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxDeltaUnhealthyNodesPercent
        {
            get;
            set;
        }

        /// <summary>The maximum tolerated percentage of upgrade domain delta unhealthy nodes that can have aggregated health state of error.</summary>
        /// <remarks>
        /// If there is any upgrade domain where the current unhealthy nodes do not respect the percentage relative to the state at the beginning of the upgrade, the cluster is unhealthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_upgrade_domain_delta_unhealthy_nodes_percent ServiceFabricCluster#max_upgrade_domain_delta_unhealthy_nodes_percent}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxUpgradeDomainDeltaUnhealthyNodesPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxUpgradeDomainDeltaUnhealthyNodesPercent
        {
            get;
            set;
        }
    }
}
