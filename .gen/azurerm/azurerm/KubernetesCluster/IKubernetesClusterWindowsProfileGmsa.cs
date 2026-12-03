using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterWindowsProfileGmsa), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterWindowsProfileGmsa")]
    public interface IKubernetesClusterWindowsProfileGmsa
    {
        /// <summary>The DNS server for Windows gMSA.</summary>
        /// <remarks>
        /// Set this to an empty string if you have configured the DNS server in the VNet which was used to create the managed cluster.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#dns_server KubernetesCluster#dns_server}
        /// </remarks>
        [JsiiProperty(name: "dnsServer", typeJson: "{\"primitive\":\"string\"}")]
        string DnsServer
        {
            get;
        }

        /// <summary>The root domain name for Windows gMSA.</summary>
        /// <remarks>
        /// Set this to an empty string if you have configured the DNS server in the VNet which was used to create the managed cluster.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#root_domain KubernetesCluster#root_domain}
        /// </remarks>
        [JsiiProperty(name: "rootDomain", typeJson: "{\"primitive\":\"string\"}")]
        string RootDomain
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterWindowsProfileGmsa), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterWindowsProfileGmsa")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterWindowsProfileGmsa
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The DNS server for Windows gMSA.</summary>
            /// <remarks>
            /// Set this to an empty string if you have configured the DNS server in the VNet which was used to create the managed cluster.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#dns_server KubernetesCluster#dns_server}
            /// </remarks>
            [JsiiProperty(name: "dnsServer", typeJson: "{\"primitive\":\"string\"}")]
            public string DnsServer
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The root domain name for Windows gMSA.</summary>
            /// <remarks>
            /// Set this to an empty string if you have configured the DNS server in the VNet which was used to create the managed cluster.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#root_domain KubernetesCluster#root_domain}
            /// </remarks>
            [JsiiProperty(name: "rootDomain", typeJson: "{\"primitive\":\"string\"}")]
            public string RootDomain
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
