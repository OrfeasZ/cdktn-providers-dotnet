using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesClusterNodePool
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterNodePoolLinuxOsConfigSysctlConfig), fullyQualifiedName: "azurerm.kubernetesClusterNodePool.KubernetesClusterNodePoolLinuxOsConfigSysctlConfig")]
    public interface IKubernetesClusterNodePoolLinuxOsConfigSysctlConfig
    {
        /// <summary>The sysctl setting fs.aio-max-nr.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_aio_max_nr KubernetesClusterNodePool#fs_aio_max_nr}
        /// </remarks>
        [JsiiProperty(name: "fsAioMaxNr", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? FsAioMaxNr
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting fs.file-max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_file_max KubernetesClusterNodePool#fs_file_max}
        /// </remarks>
        [JsiiProperty(name: "fsFileMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? FsFileMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting fs.inotify.max_user_watches.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_inotify_max_user_watches KubernetesClusterNodePool#fs_inotify_max_user_watches}
        /// </remarks>
        [JsiiProperty(name: "fsInotifyMaxUserWatches", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? FsInotifyMaxUserWatches
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting fs.nr_open.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_nr_open KubernetesClusterNodePool#fs_nr_open}
        /// </remarks>
        [JsiiProperty(name: "fsNrOpen", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? FsNrOpen
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting kernel.threads-max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#kernel_threads_max KubernetesClusterNodePool#kernel_threads_max}
        /// </remarks>
        [JsiiProperty(name: "kernelThreadsMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? KernelThreadsMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.netdev_max_backlog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_netdev_max_backlog KubernetesClusterNodePool#net_core_netdev_max_backlog}
        /// </remarks>
        [JsiiProperty(name: "netCoreNetdevMaxBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreNetdevMaxBacklog
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.optmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_optmem_max KubernetesClusterNodePool#net_core_optmem_max}
        /// </remarks>
        [JsiiProperty(name: "netCoreOptmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreOptmemMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.rmem_default.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_rmem_default KubernetesClusterNodePool#net_core_rmem_default}
        /// </remarks>
        [JsiiProperty(name: "netCoreRmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreRmemDefault
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.rmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_rmem_max KubernetesClusterNodePool#net_core_rmem_max}
        /// </remarks>
        [JsiiProperty(name: "netCoreRmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreRmemMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.somaxconn.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_somaxconn KubernetesClusterNodePool#net_core_somaxconn}
        /// </remarks>
        [JsiiProperty(name: "netCoreSomaxconn", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreSomaxconn
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.wmem_default.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_wmem_default KubernetesClusterNodePool#net_core_wmem_default}
        /// </remarks>
        [JsiiProperty(name: "netCoreWmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreWmemDefault
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.core.wmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_wmem_max KubernetesClusterNodePool#net_core_wmem_max}
        /// </remarks>
        [JsiiProperty(name: "netCoreWmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetCoreWmemMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.ip_local_port_range max value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_ip_local_port_range_max KubernetesClusterNodePool#net_ipv4_ip_local_port_range_max}
        /// </remarks>
        [JsiiProperty(name: "netIpv4IpLocalPortRangeMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4IpLocalPortRangeMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.ip_local_port_range min value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_ip_local_port_range_min KubernetesClusterNodePool#net_ipv4_ip_local_port_range_min}
        /// </remarks>
        [JsiiProperty(name: "netIpv4IpLocalPortRangeMin", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4IpLocalPortRangeMin
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh1 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh1}
        /// </remarks>
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh1", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4NeighDefaultGcThresh1
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh2 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh2}
        /// </remarks>
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh2", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4NeighDefaultGcThresh2
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh3.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh3 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh3}
        /// </remarks>
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh3", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4NeighDefaultGcThresh3
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_fin_timeout.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_fin_timeout KubernetesClusterNodePool#net_ipv4_tcp_fin_timeout}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpFinTimeout", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpFinTimeout
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_intvl.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_intvl KubernetesClusterNodePool#net_ipv4_tcp_keepalive_intvl}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpKeepaliveIntvl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpKeepaliveIntvl
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_probes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_probes KubernetesClusterNodePool#net_ipv4_tcp_keepalive_probes}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpKeepaliveProbes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpKeepaliveProbes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_time.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_time KubernetesClusterNodePool#net_ipv4_tcp_keepalive_time}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpKeepaliveTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpKeepaliveTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_max_syn_backlog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_max_syn_backlog KubernetesClusterNodePool#net_ipv4_tcp_max_syn_backlog}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpMaxSynBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpMaxSynBacklog
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.ipv4.tcp_max_tw_buckets.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_max_tw_buckets KubernetesClusterNodePool#net_ipv4_tcp_max_tw_buckets}
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpMaxTwBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetIpv4TcpMaxTwBuckets
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether sysctl setting net.ipv4.tcp_tw_reuse is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_tw_reuse KubernetesClusterNodePool#net_ipv4_tcp_tw_reuse}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "netIpv4TcpTwReuse", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? NetIpv4TcpTwReuse
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.netfilter.nf_conntrack_buckets.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_netfilter_nf_conntrack_buckets KubernetesClusterNodePool#net_netfilter_nf_conntrack_buckets}
        /// </remarks>
        [JsiiProperty(name: "netNetfilterNfConntrackBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetNetfilterNfConntrackBuckets
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting net.netfilter.nf_conntrack_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_netfilter_nf_conntrack_max KubernetesClusterNodePool#net_netfilter_nf_conntrack_max}
        /// </remarks>
        [JsiiProperty(name: "netNetfilterNfConntrackMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetNetfilterNfConntrackMax
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting vm.max_map_count.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_max_map_count KubernetesClusterNodePool#vm_max_map_count}
        /// </remarks>
        [JsiiProperty(name: "vmMaxMapCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? VmMaxMapCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting vm.swappiness.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_swappiness KubernetesClusterNodePool#vm_swappiness}
        /// </remarks>
        [JsiiProperty(name: "vmSwappiness", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? VmSwappiness
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sysctl setting vm.vfs_cache_pressure.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_vfs_cache_pressure KubernetesClusterNodePool#vm_vfs_cache_pressure}
        /// </remarks>
        [JsiiProperty(name: "vmVfsCachePressure", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? VmVfsCachePressure
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterNodePoolLinuxOsConfigSysctlConfig), fullyQualifiedName: "azurerm.kubernetesClusterNodePool.KubernetesClusterNodePoolLinuxOsConfigSysctlConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesClusterNodePool.IKubernetesClusterNodePoolLinuxOsConfigSysctlConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The sysctl setting fs.aio-max-nr.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_aio_max_nr KubernetesClusterNodePool#fs_aio_max_nr}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fsAioMaxNr", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? FsAioMaxNr
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting fs.file-max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_file_max KubernetesClusterNodePool#fs_file_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fsFileMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? FsFileMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting fs.inotify.max_user_watches.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_inotify_max_user_watches KubernetesClusterNodePool#fs_inotify_max_user_watches}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fsInotifyMaxUserWatches", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? FsInotifyMaxUserWatches
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting fs.nr_open.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#fs_nr_open KubernetesClusterNodePool#fs_nr_open}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "fsNrOpen", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? FsNrOpen
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting kernel.threads-max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#kernel_threads_max KubernetesClusterNodePool#kernel_threads_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "kernelThreadsMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? KernelThreadsMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.netdev_max_backlog.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_netdev_max_backlog KubernetesClusterNodePool#net_core_netdev_max_backlog}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreNetdevMaxBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreNetdevMaxBacklog
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.optmem_max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_optmem_max KubernetesClusterNodePool#net_core_optmem_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreOptmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreOptmemMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.rmem_default.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_rmem_default KubernetesClusterNodePool#net_core_rmem_default}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreRmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreRmemDefault
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.rmem_max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_rmem_max KubernetesClusterNodePool#net_core_rmem_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreRmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreRmemMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.somaxconn.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_somaxconn KubernetesClusterNodePool#net_core_somaxconn}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreSomaxconn", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreSomaxconn
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.wmem_default.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_wmem_default KubernetesClusterNodePool#net_core_wmem_default}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreWmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreWmemDefault
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.core.wmem_max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_core_wmem_max KubernetesClusterNodePool#net_core_wmem_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netCoreWmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetCoreWmemMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.ip_local_port_range max value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_ip_local_port_range_max KubernetesClusterNodePool#net_ipv4_ip_local_port_range_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4IpLocalPortRangeMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4IpLocalPortRangeMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.ip_local_port_range min value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_ip_local_port_range_min KubernetesClusterNodePool#net_ipv4_ip_local_port_range_min}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4IpLocalPortRangeMin", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4IpLocalPortRangeMin
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh1 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh1}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4NeighDefaultGcThresh1", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4NeighDefaultGcThresh1
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh2.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh2 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh2}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4NeighDefaultGcThresh2", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4NeighDefaultGcThresh2
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh3.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_neigh_default_gc_thresh3 KubernetesClusterNodePool#net_ipv4_neigh_default_gc_thresh3}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4NeighDefaultGcThresh3", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4NeighDefaultGcThresh3
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_fin_timeout.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_fin_timeout KubernetesClusterNodePool#net_ipv4_tcp_fin_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpFinTimeout", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpFinTimeout
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_keepalive_intvl.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_intvl KubernetesClusterNodePool#net_ipv4_tcp_keepalive_intvl}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpKeepaliveIntvl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpKeepaliveIntvl
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_keepalive_probes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_probes KubernetesClusterNodePool#net_ipv4_tcp_keepalive_probes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpKeepaliveProbes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpKeepaliveProbes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_keepalive_time.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_keepalive_time KubernetesClusterNodePool#net_ipv4_tcp_keepalive_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpKeepaliveTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpKeepaliveTime
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_max_syn_backlog.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_max_syn_backlog KubernetesClusterNodePool#net_ipv4_tcp_max_syn_backlog}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpMaxSynBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpMaxSynBacklog
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.ipv4.tcp_max_tw_buckets.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_max_tw_buckets KubernetesClusterNodePool#net_ipv4_tcp_max_tw_buckets}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpMaxTwBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetIpv4TcpMaxTwBuckets
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Whether sysctl setting net.ipv4.tcp_tw_reuse is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_ipv4_tcp_tw_reuse KubernetesClusterNodePool#net_ipv4_tcp_tw_reuse}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netIpv4TcpTwReuse", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? NetIpv4TcpTwReuse
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The sysctl setting net.netfilter.nf_conntrack_buckets.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_netfilter_nf_conntrack_buckets KubernetesClusterNodePool#net_netfilter_nf_conntrack_buckets}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netNetfilterNfConntrackBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetNetfilterNfConntrackBuckets
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting net.netfilter.nf_conntrack_max.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#net_netfilter_nf_conntrack_max KubernetesClusterNodePool#net_netfilter_nf_conntrack_max}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netNetfilterNfConntrackMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetNetfilterNfConntrackMax
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting vm.max_map_count.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_max_map_count KubernetesClusterNodePool#vm_max_map_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vmMaxMapCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? VmMaxMapCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting vm.swappiness.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_swappiness KubernetesClusterNodePool#vm_swappiness}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vmSwappiness", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? VmSwappiness
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The sysctl setting vm.vfs_cache_pressure.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster_node_pool#vm_vfs_cache_pressure KubernetesClusterNodePool#vm_vfs_cache_pressure}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vmVfsCachePressure", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? VmVfsCachePressure
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
