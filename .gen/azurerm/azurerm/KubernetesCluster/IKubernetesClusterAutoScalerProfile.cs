using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterAutoScalerProfile), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterAutoScalerProfile")]
    public interface IKubernetesClusterAutoScalerProfile
    {
        /// <summary>Detect similar node groups and balance the number of nodes between them.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#balance_similar_node_groups KubernetesCluster#balance_similar_node_groups}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "balanceSimilarNodeGroups", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? BalanceSimilarNodeGroups
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether DaemonSet pods will be gracefully terminated from empty nodes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#daemonset_eviction_for_empty_nodes_enabled KubernetesCluster#daemonset_eviction_for_empty_nodes_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "daemonsetEvictionForEmptyNodesEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? DaemonsetEvictionForEmptyNodesEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether DaemonSet pods will be gracefully terminated from non-empty nodes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#daemonset_eviction_for_occupied_nodes_enabled KubernetesCluster#daemonset_eviction_for_occupied_nodes_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "daemonsetEvictionForOccupiedNodesEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? DaemonsetEvictionForOccupiedNodesEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum number of empty nodes that can be deleted at the same time.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#empty_bulk_delete_max KubernetesCluster#empty_bulk_delete_max}
        /// </remarks>
        [JsiiProperty(name: "emptyBulkDeleteMax", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EmptyBulkDeleteMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>Expander to use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#expander KubernetesCluster#expander}
        /// </remarks>
        [JsiiProperty(name: "expander", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Expander
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether DaemonSet pods will be ignored when calculating resource utilization for scale down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#ignore_daemonsets_utilization_enabled KubernetesCluster#ignore_daemonsets_utilization_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "ignoreDaemonsetsUtilizationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IgnoreDaemonsetsUtilizationEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum number of seconds the cluster autoscaler waits for pod termination when trying to scale down a node.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_graceful_termination_sec KubernetesCluster#max_graceful_termination_sec}
        /// </remarks>
        [JsiiProperty(name: "maxGracefulTerminationSec", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MaxGracefulTerminationSec
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum time the autoscaler waits for a node to be provisioned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_node_provisioning_time KubernetesCluster#max_node_provisioning_time}
        /// </remarks>
        [JsiiProperty(name: "maxNodeProvisioningTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MaxNodeProvisioningTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum Number of allowed unready nodes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_unready_nodes KubernetesCluster#max_unready_nodes}
        /// </remarks>
        [JsiiProperty(name: "maxUnreadyNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnreadyNodes
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum percentage of unready nodes the cluster autoscaler will stop if the percentage is exceeded.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_unready_percentage KubernetesCluster#max_unready_percentage}
        /// </remarks>
        [JsiiProperty(name: "maxUnreadyPercentage", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnreadyPercentage
        {
            get
            {
                return null;
            }
        }

        /// <summary>For scenarios like burst/batch scale where you don't want CA to act before the kubernetes scheduler could schedule all the pods, you can tell CA to ignore unscheduled pods before they're a certain age.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#new_pod_scale_up_delay KubernetesCluster#new_pod_scale_up_delay}
        /// </remarks>
        [JsiiProperty(name: "newPodScaleUpDelay", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NewPodScaleUpDelay
        {
            get
            {
                return null;
            }
        }

        /// <summary>How long after the scale up of AKS nodes the scale down evaluation resumes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_add KubernetesCluster#scale_down_delay_after_add}
        /// </remarks>
        [JsiiProperty(name: "scaleDownDelayAfterAdd", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownDelayAfterAdd
        {
            get
            {
                return null;
            }
        }

        /// <summary>How long after node deletion that scale down evaluation resumes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_delete KubernetesCluster#scale_down_delay_after_delete}
        /// </remarks>
        [JsiiProperty(name: "scaleDownDelayAfterDelete", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownDelayAfterDelete
        {
            get
            {
                return null;
            }
        }

        /// <summary>How long after scale down failure that scale down evaluation resumes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_failure KubernetesCluster#scale_down_delay_after_failure}
        /// </remarks>
        [JsiiProperty(name: "scaleDownDelayAfterFailure", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownDelayAfterFailure
        {
            get
            {
                return null;
            }
        }

        /// <summary>How long a node should be unneeded before it is eligible for scale down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_unneeded KubernetesCluster#scale_down_unneeded}
        /// </remarks>
        [JsiiProperty(name: "scaleDownUnneeded", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownUnneeded
        {
            get
            {
                return null;
            }
        }

        /// <summary>How long an unready node should be unneeded before it is eligible for scale down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_unready KubernetesCluster#scale_down_unready}
        /// </remarks>
        [JsiiProperty(name: "scaleDownUnready", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownUnready
        {
            get
            {
                return null;
            }
        }

        /// <summary>Node utilization level, defined as sum of requested resources divided by capacity, below which a node can be considered for scale down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_utilization_threshold KubernetesCluster#scale_down_utilization_threshold}
        /// </remarks>
        [JsiiProperty(name: "scaleDownUtilizationThreshold", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownUtilizationThreshold
        {
            get
            {
                return null;
            }
        }

        /// <summary>How often the AKS Cluster should be re-evaluated for scale up/down.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scan_interval KubernetesCluster#scan_interval}
        /// </remarks>
        [JsiiProperty(name: "scanInterval", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScanInterval
        {
            get
            {
                return null;
            }
        }

        /// <summary>If `true` cluster autoscaler will never delete nodes with pods with local storage, for example, EmptyDir or HostPath.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#skip_nodes_with_local_storage KubernetesCluster#skip_nodes_with_local_storage}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "skipNodesWithLocalStorage", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SkipNodesWithLocalStorage
        {
            get
            {
                return null;
            }
        }

        /// <summary>If `true` cluster autoscaler will never delete nodes with pods from kube-system (except for DaemonSet or mirror pods).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#skip_nodes_with_system_pods KubernetesCluster#skip_nodes_with_system_pods}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "skipNodesWithSystemPods", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SkipNodesWithSystemPods
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterAutoScalerProfile), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterAutoScalerProfile")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterAutoScalerProfile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Detect similar node groups and balance the number of nodes between them.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#balance_similar_node_groups KubernetesCluster#balance_similar_node_groups}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "balanceSimilarNodeGroups", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? BalanceSimilarNodeGroups
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether DaemonSet pods will be gracefully terminated from empty nodes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#daemonset_eviction_for_empty_nodes_enabled KubernetesCluster#daemonset_eviction_for_empty_nodes_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "daemonsetEvictionForEmptyNodesEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? DaemonsetEvictionForEmptyNodesEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether DaemonSet pods will be gracefully terminated from non-empty nodes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#daemonset_eviction_for_occupied_nodes_enabled KubernetesCluster#daemonset_eviction_for_occupied_nodes_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "daemonsetEvictionForOccupiedNodesEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? DaemonsetEvictionForOccupiedNodesEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Maximum number of empty nodes that can be deleted at the same time.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#empty_bulk_delete_max KubernetesCluster#empty_bulk_delete_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "emptyBulkDeleteMax", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EmptyBulkDeleteMax
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Expander to use.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#expander KubernetesCluster#expander}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expander", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Expander
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether DaemonSet pods will be ignored when calculating resource utilization for scale down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#ignore_daemonsets_utilization_enabled KubernetesCluster#ignore_daemonsets_utilization_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ignoreDaemonsetsUtilizationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? IgnoreDaemonsetsUtilizationEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Maximum number of seconds the cluster autoscaler waits for pod termination when trying to scale down a node.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_graceful_termination_sec KubernetesCluster#max_graceful_termination_sec}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxGracefulTerminationSec", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MaxGracefulTerminationSec
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Maximum time the autoscaler waits for a node to be provisioned.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_node_provisioning_time KubernetesCluster#max_node_provisioning_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxNodeProvisioningTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MaxNodeProvisioningTime
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Maximum Number of allowed unready nodes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_unready_nodes KubernetesCluster#max_unready_nodes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnreadyNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnreadyNodes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Maximum percentage of unready nodes the cluster autoscaler will stop if the percentage is exceeded.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_unready_percentage KubernetesCluster#max_unready_percentage}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnreadyPercentage", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnreadyPercentage
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>For scenarios like burst/batch scale where you don't want CA to act before the kubernetes scheduler could schedule all the pods, you can tell CA to ignore unscheduled pods before they're a certain age.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#new_pod_scale_up_delay KubernetesCluster#new_pod_scale_up_delay}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "newPodScaleUpDelay", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NewPodScaleUpDelay
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How long after the scale up of AKS nodes the scale down evaluation resumes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_add KubernetesCluster#scale_down_delay_after_add}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownDelayAfterAdd", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownDelayAfterAdd
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How long after node deletion that scale down evaluation resumes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_delete KubernetesCluster#scale_down_delay_after_delete}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownDelayAfterDelete", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownDelayAfterDelete
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How long after scale down failure that scale down evaluation resumes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_delay_after_failure KubernetesCluster#scale_down_delay_after_failure}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownDelayAfterFailure", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownDelayAfterFailure
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How long a node should be unneeded before it is eligible for scale down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_unneeded KubernetesCluster#scale_down_unneeded}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownUnneeded", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownUnneeded
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How long an unready node should be unneeded before it is eligible for scale down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_unready KubernetesCluster#scale_down_unready}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownUnready", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownUnready
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Node utilization level, defined as sum of requested resources divided by capacity, below which a node can be considered for scale down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_utilization_threshold KubernetesCluster#scale_down_utilization_threshold}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownUtilizationThreshold", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownUtilizationThreshold
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>How often the AKS Cluster should be re-evaluated for scale up/down.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scan_interval KubernetesCluster#scan_interval}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scanInterval", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScanInterval
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>If `true` cluster autoscaler will never delete nodes with pods with local storage, for example, EmptyDir or HostPath.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#skip_nodes_with_local_storage KubernetesCluster#skip_nodes_with_local_storage}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "skipNodesWithLocalStorage", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SkipNodesWithLocalStorage
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>If `true` cluster autoscaler will never delete nodes with pods from kube-system (except for DaemonSet or mirror pods).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#skip_nodes_with_system_pods KubernetesCluster#skip_nodes_with_system_pods}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "skipNodesWithSystemPods", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SkipNodesWithSystemPods
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
