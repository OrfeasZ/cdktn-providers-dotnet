using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterNetworkProfileLoadBalancerProfile")]
    public class KubernetesClusterNetworkProfileLoadBalancerProfile : azurerm.KubernetesCluster.IKubernetesClusterNetworkProfileLoadBalancerProfile
    {
        /// <summary>The type of the managed inbound Load Balancer Backend Pool. See [the documentation](https://learn.microsoft.com/azure/aks/load-balancer-standard#change-the-inbound-pool-type) for more information.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#backend_pool_type KubernetesCluster#backend_pool_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "backendPoolType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BackendPoolType
        {
            get;
            set;
        }

        /// <summary>Desired outbound flow idle timeout in minutes for the cluster load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#idle_timeout_in_minutes KubernetesCluster#idle_timeout_in_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "idleTimeoutInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? IdleTimeoutInMinutes
        {
            get;
            set;
        }

        /// <summary>Count of desired managed outbound IPs for the cluster load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#managed_outbound_ip_count KubernetesCluster#managed_outbound_ip_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "managedOutboundIpCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ManagedOutboundIpCount
        {
            get;
            set;
        }

        /// <summary>The desired number of IPv6 outbound IPs created and managed by Azure for the cluster load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#managed_outbound_ipv6_count KubernetesCluster#managed_outbound_ipv6_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "managedOutboundIpv6Count", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ManagedOutboundIpv6Count
        {
            get;
            set;
        }

        /// <summary>The ID of the Public IP Addresses which should be used for outbound communication for the cluster load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#outbound_ip_address_ids KubernetesCluster#outbound_ip_address_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "outboundIpAddressIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? OutboundIpAddressIds
        {
            get;
            set;
        }

        /// <summary>The ID of the outbound Public IP Address Prefixes which should be used for the cluster load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#outbound_ip_prefix_ids KubernetesCluster#outbound_ip_prefix_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "outboundIpPrefixIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? OutboundIpPrefixIds
        {
            get;
            set;
        }

        /// <summary>Number of desired SNAT port for each VM in the clusters load balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#outbound_ports_allocated KubernetesCluster#outbound_ports_allocated}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "outboundPortsAllocated", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? OutboundPortsAllocated
        {
            get;
            set;
        }
    }
}
