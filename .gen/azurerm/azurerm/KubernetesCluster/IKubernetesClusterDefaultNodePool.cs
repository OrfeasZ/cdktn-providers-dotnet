using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterDefaultNodePool), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePool")]
    public interface IKubernetesClusterDefaultNodePool
    {
        /// <summary>The name which should be used for the default Kubernetes Node Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#name KubernetesCluster#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Whether [the Kubernetes Auto Scaler](https://learn.microsoft.com/azure/aks/cluster-autoscaler) should be enabled for this Node Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#auto_scaling_enabled KubernetesCluster#auto_scaling_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "autoScalingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? AutoScalingEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Capacity Reservation Group within which this AKS Cluster should be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#capacity_reservation_group_id KubernetesCluster#capacity_reservation_group_id}
        /// </remarks>
        [JsiiProperty(name: "capacityReservationGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CapacityReservationGroupId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether the nodes in this Node Pool should have Federal Information Processing Standard enabled.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when changing this block.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fips_enabled KubernetesCluster#fips_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "fipsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? FipsEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The driver type for GPU nodes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#gpu_driver KubernetesCluster#gpu_driver}
        /// </remarks>
        [JsiiProperty(name: "gpuDriver", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? GpuDriver
        {
            get
            {
                return null;
            }
        }

        /// <summary>The GPU MIG instance profile for supported GPU VM SKU.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#gpu_instance KubernetesCluster#gpu_instance}
        /// </remarks>
        [JsiiProperty(name: "gpuInstance", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? GpuInstance
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether the nodes in the Default Node Pool should have host encryption enabled.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#host_encryption_enabled KubernetesCluster#host_encryption_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "hostEncryptionEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? HostEncryptionEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Host Group within which this AKS Cluster should be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#host_group_id KubernetesCluster#host_group_id}
        /// </remarks>
        [JsiiProperty(name: "hostGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HostGroupId
        {
            get
            {
                return null;
            }
        }

        /// <summary>kubelet_config block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#kubelet_config KubernetesCluster#kubelet_config}
        /// </remarks>
        [JsiiProperty(name: "kubeletConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolKubeletConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolKubeletConfig? KubeletConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of disk used by kubelet. `temporary_name_for_rotation` must be specified when changing this block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#kubelet_disk_type KubernetesCluster#kubelet_disk_type}
        /// </remarks>
        [JsiiProperty(name: "kubeletDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? KubeletDiskType
        {
            get
            {
                return null;
            }
        }

        /// <summary>linux_os_config block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#linux_os_config KubernetesCluster#linux_os_config}
        /// </remarks>
        [JsiiProperty(name: "linuxOsConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfig? LinuxOsConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number of nodes which should exist in this Node Pool.</summary>
        /// <remarks>
        /// If specified this must be between <c>1</c> and <c>1000</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_count KubernetesCluster#max_count}
        /// </remarks>
        [JsiiProperty(name: "maxCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number of pods that can run on each agent. `temporary_name_for_rotation` must be specified when changing this property.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_pods KubernetesCluster#max_pods}
        /// </remarks>
        [JsiiProperty(name: "maxPods", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxPods
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimum number of nodes which should exist in this Node Pool.</summary>
        /// <remarks>
        /// If specified this must be between <c>1</c> and <c>1000</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#min_count KubernetesCluster#min_count}
        /// </remarks>
        [JsiiProperty(name: "minCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MinCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The initial number of nodes which should exist in this Node Pool.</summary>
        /// <remarks>
        /// If specified this must be between <c>1</c> and <c>1000</c> and between <c>min_count</c> and <c>max_count</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_count KubernetesCluster#node_count}
        /// </remarks>
        [JsiiProperty(name: "nodeCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NodeCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>A map of Kubernetes labels which should be applied to nodes in the Default Node Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_labels KubernetesCluster#node_labels}
        /// </remarks>
        [JsiiProperty(name: "nodeLabels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? NodeLabels
        {
            get
            {
                return null;
            }
        }

        /// <summary>node_network_profile block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_network_profile KubernetesCluster#node_network_profile}
        /// </remarks>
        [JsiiProperty(name: "nodeNetworkProfile", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolNodeNetworkProfile\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolNodeNetworkProfile? NodeNetworkProfile
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether nodes in this Node Pool should have a Public IP Address.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_public_ip_enabled KubernetesCluster#node_public_ip_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "nodePublicIpEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? NodePublicIpEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Resource ID for the Public IP Addresses Prefix for the nodes in this Node Pool. `node_public_ip_enabled` should be `true`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_public_ip_prefix_id KubernetesCluster#node_public_ip_prefix_id}
        /// </remarks>
        [JsiiProperty(name: "nodePublicIpPrefixId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NodePublicIpPrefixId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Enabling this option will taint default node pool with `CriticalAddonsOnly=true:NoSchedule` taint. `temporary_name_for_rotation` must be specified when changing this property.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#only_critical_addons_enabled KubernetesCluster#only_critical_addons_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "onlyCriticalAddonsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? OnlyCriticalAddonsEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Version of Kubernetes used for the Agents.</summary>
        /// <remarks>
        /// If not specified, the default node pool will be created with the version specified by <c>kubernetes_version</c>. If both are unspecified, the latest recommended version will be used at provisioning time (but won't auto-upgrade). AKS does not require an exact patch version to be specified, minor version aliases such as <c>1.22</c> are also supported. - The minor version's latest GA patch is automatically chosen in that case. More details can be found in <a href="https://learn.microsoft.com/azure/aks/supported-kubernetes-versions?tabs=azure-cli#alias-minor-version">the documentation</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#orchestrator_version KubernetesCluster#orchestrator_version}
        /// </remarks>
        [JsiiProperty(name: "orchestratorVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OrchestratorVersion
        {
            get
            {
                return null;
            }
        }

        /// <summary>The size of the OS Disk which should be used for each agent in the Node Pool.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when attempting a change.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_disk_size_gb KubernetesCluster#os_disk_size_gb}
        /// </remarks>
        [JsiiProperty(name: "osDiskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? OsDiskSizeGb
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of disk which should be used for the Operating System.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when attempting a change.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_disk_type KubernetesCluster#os_disk_type}
        /// </remarks>
        [JsiiProperty(name: "osDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OsDiskType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The OS SKU used by the agent pool.</summary>
        /// <remarks>
        /// If not specified, changing between <c>AzureLinux</c> and <c>Ubuntu</c> does not replace the resource; otherwise <c>temporary_name_for_rotation</c> must be specified when attempting a change.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_sku KubernetesCluster#os_sku}
        /// </remarks>
        [JsiiProperty(name: "osSku", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OsSku
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Subnet where the pods in the default Node Pool should exist.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#pod_subnet_id KubernetesCluster#pod_subnet_id}
        /// </remarks>
        [JsiiProperty(name: "podSubnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PodSubnetId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Proximity Placement Group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#proximity_placement_group_id KubernetesCluster#proximity_placement_group_id}
        /// </remarks>
        [JsiiProperty(name: "proximityPlacementGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ProximityPlacementGroupId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The autoscaling behaviour of the Kubernetes Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_mode KubernetesCluster#scale_down_mode}
        /// </remarks>
        [JsiiProperty(name: "scaleDownMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScaleDownMode
        {
            get
            {
                return null;
            }
        }

        /// <summary>security block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#security KubernetesCluster#security}
        /// </remarks>
        [JsiiProperty(name: "security", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolSecurity\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolSecurity? Security
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Snapshot which should be used to create this default Node Pool.</summary>
        /// <remarks>
        /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#snapshot_id KubernetesCluster#snapshot_id}
        /// </remarks>
        [JsiiProperty(name: "snapshotId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SnapshotId
        {
            get
            {
                return null;
            }
        }

        /// <summary>A mapping of tags which should be assigned to the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#tags KubernetesCluster#tags}
        /// </remarks>
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the temporary node pool used to cycle the default node pool for VM resizing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#temporary_name_for_rotation KubernetesCluster#temporary_name_for_rotation}
        /// </remarks>
        [JsiiProperty(name: "temporaryNameForRotation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TemporaryNameForRotation
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of Node Pool which should be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#type KubernetesCluster#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Type
        {
            get
            {
                return null;
            }
        }

        /// <summary>Used to specify whether the UltraSSD is enabled in the Default Node Pool.</summary>
        /// <remarks>
        /// See <a href="https://learn.microsoft.com/azure/aks/use-ultra-disks">the documentation</a> for more information. <c>temporary_name_for_rotation</c> must be specified when attempting a change.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#ultra_ssd_enabled KubernetesCluster#ultra_ssd_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "ultraSsdEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? UltraSsdEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>upgrade_settings block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#upgrade_settings KubernetesCluster#upgrade_settings}
        /// </remarks>
        [JsiiProperty(name: "upgradeSettings", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolUpgradeSettings\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolUpgradeSettings? UpgradeSettings
        {
            get
            {
                return null;
            }
        }

        /// <summary>The size of the Virtual Machine, such as `Standard_DS2_v2`. `temporary_name_for_rotation` must be specified when attempting a resize.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vm_size KubernetesCluster#vm_size}
        /// </remarks>
        [JsiiProperty(name: "vmSize", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? VmSize
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of a Subnet where the Kubernetes Node Pool should exist.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vnet_subnet_id KubernetesCluster#vnet_subnet_id}
        /// </remarks>
        [JsiiProperty(name: "vnetSubnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? VnetSubnetId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The workload runtime used by the node pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#workload_runtime KubernetesCluster#workload_runtime}
        /// </remarks>
        [JsiiProperty(name: "workloadRuntime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? WorkloadRuntime
        {
            get
            {
                return null;
            }
        }

        /// <summary>A set of availability zones to deploy to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#zones KubernetesCluster#zones}
        /// </remarks>
        [JsiiProperty(name: "zones", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Zones
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterDefaultNodePool), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePool")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePool
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name which should be used for the default Kubernetes Node Pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#name KubernetesCluster#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether [the Kubernetes Auto Scaler](https://learn.microsoft.com/azure/aks/cluster-autoscaler) should be enabled for this Node Pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#auto_scaling_enabled KubernetesCluster#auto_scaling_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "autoScalingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? AutoScalingEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The ID of the Capacity Reservation Group within which this AKS Cluster should be created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#capacity_reservation_group_id KubernetesCluster#capacity_reservation_group_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "capacityReservationGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CapacityReservationGroupId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether the nodes in this Node Pool should have Federal Information Processing Standard enabled.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when changing this block.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fips_enabled KubernetesCluster#fips_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fipsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? FipsEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The driver type for GPU nodes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#gpu_driver KubernetesCluster#gpu_driver}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "gpuDriver", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? GpuDriver
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The GPU MIG instance profile for supported GPU VM SKU.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#gpu_instance KubernetesCluster#gpu_instance}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "gpuInstance", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? GpuInstance
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether the nodes in the Default Node Pool should have host encryption enabled.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#host_encryption_enabled KubernetesCluster#host_encryption_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "hostEncryptionEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? HostEncryptionEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The ID of the Host Group within which this AKS Cluster should be created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#host_group_id KubernetesCluster#host_group_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "hostGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HostGroupId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>kubelet_config block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#kubelet_config KubernetesCluster#kubelet_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "kubeletConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolKubeletConfig\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolKubeletConfig? KubeletConfig
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolKubeletConfig?>();
            }

            /// <summary>The type of disk used by kubelet. `temporary_name_for_rotation` must be specified when changing this block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#kubelet_disk_type KubernetesCluster#kubelet_disk_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "kubeletDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? KubeletDiskType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>linux_os_config block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#linux_os_config KubernetesCluster#linux_os_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "linuxOsConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfig\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfig? LinuxOsConfig
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfig?>();
            }

            /// <summary>The maximum number of nodes which should exist in this Node Pool.</summary>
            /// <remarks>
            /// If specified this must be between <c>1</c> and <c>1000</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_count KubernetesCluster#max_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum number of pods that can run on each agent. `temporary_name_for_rotation` must be specified when changing this property.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#max_pods KubernetesCluster#max_pods}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxPods", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxPods
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The minimum number of nodes which should exist in this Node Pool.</summary>
            /// <remarks>
            /// If specified this must be between <c>1</c> and <c>1000</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#min_count KubernetesCluster#min_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "minCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MinCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The initial number of nodes which should exist in this Node Pool.</summary>
            /// <remarks>
            /// If specified this must be between <c>1</c> and <c>1000</c> and between <c>min_count</c> and <c>max_count</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_count KubernetesCluster#node_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodeCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NodeCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>A map of Kubernetes labels which should be applied to nodes in the Default Node Pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_labels KubernetesCluster#node_labels}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodeLabels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? NodeLabels
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>node_network_profile block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_network_profile KubernetesCluster#node_network_profile}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodeNetworkProfile", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolNodeNetworkProfile\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolNodeNetworkProfile? NodeNetworkProfile
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolNodeNetworkProfile?>();
            }

            /// <summary>Whether nodes in this Node Pool should have a Public IP Address.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_public_ip_enabled KubernetesCluster#node_public_ip_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodePublicIpEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? NodePublicIpEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Resource ID for the Public IP Addresses Prefix for the nodes in this Node Pool. `node_public_ip_enabled` should be `true`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#node_public_ip_prefix_id KubernetesCluster#node_public_ip_prefix_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodePublicIpPrefixId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NodePublicIpPrefixId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Enabling this option will taint default node pool with `CriticalAddonsOnly=true:NoSchedule` taint. `temporary_name_for_rotation` must be specified when changing this property.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#only_critical_addons_enabled KubernetesCluster#only_critical_addons_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "onlyCriticalAddonsEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? OnlyCriticalAddonsEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Version of Kubernetes used for the Agents.</summary>
            /// <remarks>
            /// If not specified, the default node pool will be created with the version specified by <c>kubernetes_version</c>. If both are unspecified, the latest recommended version will be used at provisioning time (but won't auto-upgrade). AKS does not require an exact patch version to be specified, minor version aliases such as <c>1.22</c> are also supported. - The minor version's latest GA patch is automatically chosen in that case. More details can be found in <a href="https://learn.microsoft.com/azure/aks/supported-kubernetes-versions?tabs=azure-cli#alias-minor-version">the documentation</a>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#orchestrator_version KubernetesCluster#orchestrator_version}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "orchestratorVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OrchestratorVersion
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The size of the OS Disk which should be used for each agent in the Node Pool.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when attempting a change.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_disk_size_gb KubernetesCluster#os_disk_size_gb}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "osDiskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? OsDiskSizeGb
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The type of disk which should be used for the Operating System.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when attempting a change.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_disk_type KubernetesCluster#os_disk_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "osDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OsDiskType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The OS SKU used by the agent pool.</summary>
            /// <remarks>
            /// If not specified, changing between <c>AzureLinux</c> and <c>Ubuntu</c> does not replace the resource; otherwise <c>temporary_name_for_rotation</c> must be specified when attempting a change.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#os_sku KubernetesCluster#os_sku}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "osSku", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OsSku
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Subnet where the pods in the default Node Pool should exist.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#pod_subnet_id KubernetesCluster#pod_subnet_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "podSubnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PodSubnetId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Proximity Placement Group.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#proximity_placement_group_id KubernetesCluster#proximity_placement_group_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "proximityPlacementGroupId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ProximityPlacementGroupId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The autoscaling behaviour of the Kubernetes Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#scale_down_mode KubernetesCluster#scale_down_mode}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scaleDownMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScaleDownMode
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>security block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#security KubernetesCluster#security}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "security", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolSecurity\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolSecurity? Security
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolSecurity?>();
            }

            /// <summary>The ID of the Snapshot which should be used to create this default Node Pool.</summary>
            /// <remarks>
            /// <c>temporary_name_for_rotation</c> must be specified when changing this property.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#snapshot_id KubernetesCluster#snapshot_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "snapshotId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SnapshotId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A mapping of tags which should be assigned to the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#tags KubernetesCluster#tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Tags
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The name of the temporary node pool used to cycle the default node pool for VM resizing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#temporary_name_for_rotation KubernetesCluster#temporary_name_for_rotation}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "temporaryNameForRotation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TemporaryNameForRotation
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The type of Node Pool which should be created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#type KubernetesCluster#type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Type
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Used to specify whether the UltraSSD is enabled in the Default Node Pool.</summary>
            /// <remarks>
            /// See <a href="https://learn.microsoft.com/azure/aks/use-ultra-disks">the documentation</a> for more information. <c>temporary_name_for_rotation</c> must be specified when attempting a change.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#ultra_ssd_enabled KubernetesCluster#ultra_ssd_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ultraSsdEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? UltraSsdEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>upgrade_settings block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#upgrade_settings KubernetesCluster#upgrade_settings}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "upgradeSettings", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolUpgradeSettings\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolUpgradeSettings? UpgradeSettings
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolUpgradeSettings?>();
            }

            /// <summary>The size of the Virtual Machine, such as `Standard_DS2_v2`. `temporary_name_for_rotation` must be specified when attempting a resize.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vm_size KubernetesCluster#vm_size}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vmSize", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? VmSize
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of a Subnet where the Kubernetes Node Pool should exist.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vnet_subnet_id KubernetesCluster#vnet_subnet_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vnetSubnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? VnetSubnetId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The workload runtime used by the node pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#workload_runtime KubernetesCluster#workload_runtime}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "workloadRuntime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? WorkloadRuntime
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A set of availability zones to deploy to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#zones KubernetesCluster#zones}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "zones", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Zones
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
