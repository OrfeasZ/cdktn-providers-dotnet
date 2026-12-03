using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig")]
    public class KubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig : azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig
    {
        /// <summary>The sysctl setting fs.aio-max-nr.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fs_aio_max_nr KubernetesCluster#fs_aio_max_nr}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fsAioMaxNr", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? FsAioMaxNr
        {
            get;
            set;
        }

        /// <summary>The sysctl setting fs.file-max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fs_file_max KubernetesCluster#fs_file_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fsFileMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? FsFileMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting fs.inotify.max_user_watches.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fs_inotify_max_user_watches KubernetesCluster#fs_inotify_max_user_watches}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fsInotifyMaxUserWatches", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? FsInotifyMaxUserWatches
        {
            get;
            set;
        }

        /// <summary>The sysctl setting fs.nr_open.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#fs_nr_open KubernetesCluster#fs_nr_open}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "fsNrOpen", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? FsNrOpen
        {
            get;
            set;
        }

        /// <summary>The sysctl setting kernel.threads-max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#kernel_threads_max KubernetesCluster#kernel_threads_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "kernelThreadsMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? KernelThreadsMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.netdev_max_backlog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_netdev_max_backlog KubernetesCluster#net_core_netdev_max_backlog}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreNetdevMaxBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreNetdevMaxBacklog
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.optmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_optmem_max KubernetesCluster#net_core_optmem_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreOptmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreOptmemMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.rmem_default.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_rmem_default KubernetesCluster#net_core_rmem_default}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreRmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreRmemDefault
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.rmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_rmem_max KubernetesCluster#net_core_rmem_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreRmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreRmemMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.somaxconn.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_somaxconn KubernetesCluster#net_core_somaxconn}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreSomaxconn", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreSomaxconn
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.wmem_default.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_wmem_default KubernetesCluster#net_core_wmem_default}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreWmemDefault", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreWmemDefault
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.core.wmem_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_core_wmem_max KubernetesCluster#net_core_wmem_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netCoreWmemMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetCoreWmemMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.ip_local_port_range max value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_ip_local_port_range_max KubernetesCluster#net_ipv4_ip_local_port_range_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4IpLocalPortRangeMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4IpLocalPortRangeMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.ip_local_port_range min value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_ip_local_port_range_min KubernetesCluster#net_ipv4_ip_local_port_range_min}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4IpLocalPortRangeMin", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4IpLocalPortRangeMin
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_neigh_default_gc_thresh1 KubernetesCluster#net_ipv4_neigh_default_gc_thresh1}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh1", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4NeighDefaultGcThresh1
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_neigh_default_gc_thresh2 KubernetesCluster#net_ipv4_neigh_default_gc_thresh2}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh2", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4NeighDefaultGcThresh2
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.neigh.default.gc_thresh3.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_neigh_default_gc_thresh3 KubernetesCluster#net_ipv4_neigh_default_gc_thresh3}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4NeighDefaultGcThresh3", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4NeighDefaultGcThresh3
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_fin_timeout.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_fin_timeout KubernetesCluster#net_ipv4_tcp_fin_timeout}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpFinTimeout", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpFinTimeout
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_intvl.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_keepalive_intvl KubernetesCluster#net_ipv4_tcp_keepalive_intvl}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpKeepaliveIntvl", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpKeepaliveIntvl
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_probes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_keepalive_probes KubernetesCluster#net_ipv4_tcp_keepalive_probes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpKeepaliveProbes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpKeepaliveProbes
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_keepalive_time.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_keepalive_time KubernetesCluster#net_ipv4_tcp_keepalive_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpKeepaliveTime", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpKeepaliveTime
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_max_syn_backlog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_max_syn_backlog KubernetesCluster#net_ipv4_tcp_max_syn_backlog}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpMaxSynBacklog", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpMaxSynBacklog
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.ipv4.tcp_max_tw_buckets.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_max_tw_buckets KubernetesCluster#net_ipv4_tcp_max_tw_buckets}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpMaxTwBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetIpv4TcpMaxTwBuckets
        {
            get;
            set;
        }

        private object? _netIpv4TcpTwReuse;

        /// <summary>Whether sysctl setting net.ipv4.tcp_tw_reuse is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_ipv4_tcp_tw_reuse KubernetesCluster#net_ipv4_tcp_tw_reuse}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netIpv4TcpTwReuse", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? NetIpv4TcpTwReuse
        {
            get => _netIpv4TcpTwReuse;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _netIpv4TcpTwReuse = value;
            }
        }

        /// <summary>The sysctl setting net.netfilter.nf_conntrack_buckets.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_netfilter_nf_conntrack_buckets KubernetesCluster#net_netfilter_nf_conntrack_buckets}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netNetfilterNfConntrackBuckets", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetNetfilterNfConntrackBuckets
        {
            get;
            set;
        }

        /// <summary>The sysctl setting net.netfilter.nf_conntrack_max.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#net_netfilter_nf_conntrack_max KubernetesCluster#net_netfilter_nf_conntrack_max}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "netNetfilterNfConntrackMax", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetNetfilterNfConntrackMax
        {
            get;
            set;
        }

        /// <summary>The sysctl setting vm.max_map_count.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vm_max_map_count KubernetesCluster#vm_max_map_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "vmMaxMapCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? VmMaxMapCount
        {
            get;
            set;
        }

        /// <summary>The sysctl setting vm.swappiness.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vm_swappiness KubernetesCluster#vm_swappiness}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "vmSwappiness", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? VmSwappiness
        {
            get;
            set;
        }

        /// <summary>The sysctl setting vm.vfs_cache_pressure.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#vm_vfs_cache_pressure KubernetesCluster#vm_vfs_cache_pressure}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "vmVfsCachePressure", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? VmVfsCachePressure
        {
            get;
            set;
        }
    }
}
