using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolUpgradeSettings")]
    public class KubernetesClusterDefaultNodePoolUpgradeSettings : azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolUpgradeSettings
    {
        /// <summary>The maximum number or percentage of nodes which will be added to the Node Pool size during an upgrade.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_surge KubernetesCluster#max_surge}
        /// </remarks>
        [JsiiProperty(name: "maxSurge", typeJson: "{\"primitive\":\"string\"}")]
        public string MaxSurge
        {
            get;
            set;
        }

        /// <summary>The amount of time in minutes to wait on eviction of pods and graceful termination per node.</summary>
        /// <remarks>
        /// This eviction wait time honours pod disruption budgets for upgrades. If this time is exceeded, the upgrade fails. Unsetting this after configuring it will force a new resource to be created.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#drain_timeout_in_minutes KubernetesCluster#drain_timeout_in_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "drainTimeoutInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DrainTimeoutInMinutes
        {
            get;
            set;
        }

        /// <summary>The amount of time in minutes to wait after draining a node and before reimaging and moving on to next node.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_soak_duration_in_minutes KubernetesCluster#node_soak_duration_in_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "nodeSoakDurationInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NodeSoakDurationInMinutes
        {
            get;
            set;
        }

        /// <summary>The action when a node is undrainable during upgrade.</summary>
        /// <remarks>
        /// Unsetting this after configuring it will force a new resource to be created.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#undrainable_node_behavior KubernetesCluster#undrainable_node_behavior}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "undrainableNodeBehavior", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UndrainableNodeBehavior
        {
            get;
            set;
        }
    }
}
