using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterUpgradePolicyHealthPolicy), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyHealthPolicy")]
    public interface IServiceFabricClusterUpgradePolicyHealthPolicy
    {
        /// <summary>The maximum tolerated percentage of applications that can have aggregated health state of error.</summary>
        /// <remarks>
        /// If the upgrade exceeds this percentage, the cluster is unhealthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_unhealthy_applications_percent ServiceFabricCluster#max_unhealthy_applications_percent}
        /// </remarks>
        [JsiiProperty(name: "maxUnhealthyApplicationsPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnhealthyApplicationsPercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum tolerated percentage of nodes that can have aggregated health states of error.</summary>
        /// <remarks>
        /// If an upgrade exceeds this percentage, the cluster is unhealthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_unhealthy_nodes_percent ServiceFabricCluster#max_unhealthy_nodes_percent}
        /// </remarks>
        [JsiiProperty(name: "maxUnhealthyNodesPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnhealthyNodesPercent
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterUpgradePolicyHealthPolicy), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyHealthPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyHealthPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The maximum tolerated percentage of applications that can have aggregated health state of error.</summary>
            /// <remarks>
            /// If the upgrade exceeds this percentage, the cluster is unhealthy.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_unhealthy_applications_percent ServiceFabricCluster#max_unhealthy_applications_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnhealthyApplicationsPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnhealthyApplicationsPercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum tolerated percentage of nodes that can have aggregated health states of error.</summary>
            /// <remarks>
            /// If an upgrade exceeds this percentage, the cluster is unhealthy.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#max_unhealthy_nodes_percent ServiceFabricCluster#max_unhealthy_nodes_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnhealthyNodesPercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnhealthyNodesPercent
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
