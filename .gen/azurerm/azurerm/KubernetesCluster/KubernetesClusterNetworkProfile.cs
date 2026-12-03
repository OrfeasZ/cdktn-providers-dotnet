using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterNetworkProfile")]
    public class KubernetesClusterNetworkProfile : azurerm.KubernetesCluster.IKubernetesClusterNetworkProfile
    {
        /// <summary>Network plugin to use for networking.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#network_plugin KubernetesCluster#network_plugin}
        /// </remarks>
        [JsiiProperty(name: "networkPlugin", typeJson: "{\"primitive\":\"string\"}")]
        public string NetworkPlugin
        {
            get;
            set;
        }

        /// <summary>advanced_networking block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#advanced_networking KubernetesCluster#advanced_networking}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "advancedNetworking", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterNetworkProfileAdvancedNetworking\"}", isOptional: true)]
        public azurerm.KubernetesCluster.IKubernetesClusterNetworkProfileAdvancedNetworking? AdvancedNetworking
        {
            get;
            set;
        }

        /// <summary>IP address within the Kubernetes service address range that will be used by cluster service discovery (kube-dns).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#dns_service_ip KubernetesCluster#dns_service_ip}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dnsServiceIp", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DnsServiceIp
        {
            get;
            set;
        }

        /// <summary>A list of IP versions the Kubernetes Cluster will use to assign IP addresses to its nodes and pods.</summary>
        /// <remarks>
        /// <c>IPv4</c> must always be specified.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#ip_versions KubernetesCluster#ip_versions}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "ipVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IpVersions
        {
            get;
            set;
        }

        /// <summary>load_balancer_profile block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#load_balancer_profile KubernetesCluster#load_balancer_profile}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "loadBalancerProfile", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterNetworkProfileLoadBalancerProfile\"}", isOptional: true)]
        public azurerm.KubernetesCluster.IKubernetesClusterNetworkProfileLoadBalancerProfile? LoadBalancerProfile
        {
            get;
            set;
        }

        /// <summary>The SKU of the Load Balancer used for this Kubernetes Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#load_balancer_sku KubernetesCluster#load_balancer_sku}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "loadBalancerSku", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LoadBalancerSku
        {
            get;
            set;
        }

        /// <summary>nat_gateway_profile block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#nat_gateway_profile KubernetesCluster#nat_gateway_profile}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "natGatewayProfile", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterNetworkProfileNatGatewayProfile\"}", isOptional: true)]
        public azurerm.KubernetesCluster.IKubernetesClusterNetworkProfileNatGatewayProfile? NatGatewayProfile
        {
            get;
            set;
        }

        /// <summary>The data plane used for building the Kubernetes network. Disabling this forces a new resource to be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#network_data_plane KubernetesCluster#network_data_plane}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "networkDataPlane", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NetworkDataPlane
        {
            get;
            set;
        }

        /// <summary>Network mode to be used with Azure CNI.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#network_mode KubernetesCluster#network_mode}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "networkMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NetworkMode
        {
            get;
            set;
        }

        /// <summary>The network plugin mode used for building the Kubernetes network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#network_plugin_mode KubernetesCluster#network_plugin_mode}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "networkPluginMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NetworkPluginMode
        {
            get;
            set;
        }

        /// <summary>Sets up network policy to be used with Azure CNI.</summary>
        /// <remarks>
        /// <a href="https://learn.microsoft.com/azure/aks/use-network-policies">Network policy allows us to control the traffic flow between pods</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#network_policy KubernetesCluster#network_policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "networkPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NetworkPolicy
        {
            get;
            set;
        }

        /// <summary>The outbound (egress) routing method which should be used for this Kubernetes Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#outbound_type KubernetesCluster#outbound_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "outboundType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? OutboundType
        {
            get;
            set;
        }

        /// <summary>The CIDR to use for pod IP addresses.</summary>
        /// <remarks>
        /// This field can only be set when <c>network_plugin</c> is set to <c>kubenet</c> or <c>network_plugin_mode</c> is set to <c>overlay</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#pod_cidr KubernetesCluster#pod_cidr}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "podCidr", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PodCidr
        {
            get;
            set;
        }

        /// <summary>A list of CIDRs to use for pod IP addresses.</summary>
        /// <remarks>
        /// For single-stack networking a single IPv4 CIDR is expected. For dual-stack networking an IPv4 and IPv6 CIDR are expected.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#pod_cidrs KubernetesCluster#pod_cidrs}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "podCidrs", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? PodCidrs
        {
            get;
            set;
        }

        /// <summary>The Network Range used by the Kubernetes service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#service_cidr KubernetesCluster#service_cidr}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "serviceCidr", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ServiceCidr
        {
            get;
            set;
        }

        /// <summary>A list of CIDRs to use for Kubernetes services.</summary>
        /// <remarks>
        /// For single-stack networking a single IPv4 CIDR is expected. For dual-stack networking an IPv4 and IPv6 CIDR are expected.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#service_cidrs KubernetesCluster#service_cidrs}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "serviceCidrs", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ServiceCidrs
        {
            get;
            set;
        }
    }
}
