using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesClusterNodePool
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterNodePoolUpgradeSettings), fullyQualifiedName: "azurerm.kubernetesClusterNodePool.KubernetesClusterNodePoolUpgradeSettings")]
    public interface IKubernetesClusterNodePoolUpgradeSettings
    {
        /// <summary>The amount of time in minutes to wait on eviction of pods and graceful termination per node.</summary>
        /// <remarks>
        /// This eviction wait time honours waiting on pod disruption budgets. If this time is exceeded, the upgrade fails. Unsetting this after configuring it will force a new resource to be created.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#drain_timeout_in_minutes KubernetesClusterNodePool#drain_timeout_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "drainTimeoutInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DrainTimeoutInMinutes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number or percentage of nodes which will be added to the Node Pool size during an upgrade.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#max_surge KubernetesClusterNodePool#max_surge}
        /// </remarks>
        [JsiiProperty(name: "maxSurge", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MaxSurge
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number or percentage of nodes which can be unavailable during the upgrade.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#max_unavailable KubernetesClusterNodePool#max_unavailable}
        /// </remarks>
        [JsiiProperty(name: "maxUnavailable", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MaxUnavailable
        {
            get
            {
                return null;
            }
        }

        /// <summary>The amount of time in minutes to wait after draining a node and before reimaging and moving on to next node.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#node_soak_duration_in_minutes KubernetesClusterNodePool#node_soak_duration_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "nodeSoakDurationInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NodeSoakDurationInMinutes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The action when a node is undrainable during upgrade.</summary>
        /// <remarks>
        /// Unsetting this after configuring it will force a new resource to be created.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#undrainable_node_behavior KubernetesClusterNodePool#undrainable_node_behavior}
        /// </remarks>
        [JsiiProperty(name: "undrainableNodeBehavior", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UndrainableNodeBehavior
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterNodePoolUpgradeSettings), fullyQualifiedName: "azurerm.kubernetesClusterNodePool.KubernetesClusterNodePoolUpgradeSettings")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesClusterNodePool.IKubernetesClusterNodePoolUpgradeSettings
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The amount of time in minutes to wait on eviction of pods and graceful termination per node.</summary>
            /// <remarks>
            /// This eviction wait time honours waiting on pod disruption budgets. If this time is exceeded, the upgrade fails. Unsetting this after configuring it will force a new resource to be created.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#drain_timeout_in_minutes KubernetesClusterNodePool#drain_timeout_in_minutes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "drainTimeoutInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DrainTimeoutInMinutes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum number or percentage of nodes which will be added to the Node Pool size during an upgrade.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#max_surge KubernetesClusterNodePool#max_surge}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxSurge", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MaxSurge
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The maximum number or percentage of nodes which can be unavailable during the upgrade.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#max_unavailable KubernetesClusterNodePool#max_unavailable}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnavailable", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MaxUnavailable
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The amount of time in minutes to wait after draining a node and before reimaging and moving on to next node.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#node_soak_duration_in_minutes KubernetesClusterNodePool#node_soak_duration_in_minutes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodeSoakDurationInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NodeSoakDurationInMinutes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The action when a node is undrainable during upgrade.</summary>
            /// <remarks>
            /// Unsetting this after configuring it will force a new resource to be created.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#undrainable_node_behavior KubernetesClusterNodePool#undrainable_node_behavior}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "undrainableNodeBehavior", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UndrainableNodeBehavior
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
