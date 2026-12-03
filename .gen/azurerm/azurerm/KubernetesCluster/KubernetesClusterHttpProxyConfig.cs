using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterHttpProxyConfig")]
    public class KubernetesClusterHttpProxyConfig : azurerm.KubernetesCluster.IKubernetesClusterHttpProxyConfig
    {
        /// <summary>The proxy address to be used when communicating over HTTP.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#http_proxy KubernetesCluster#http_proxy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "httpProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? HttpProxy
        {
            get;
            set;
        }

        /// <summary>The proxy address to be used when communicating over HTTPS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#https_proxy KubernetesCluster#https_proxy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "httpsProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? HttpsProxy
        {
            get;
            set;
        }

        /// <summary>The list of domains that will not use the proxy for communication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#no_proxy KubernetesCluster#no_proxy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "noProxy", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? NoProxy
        {
            get;
            set;
        }

        /// <summary>The base64 encoded alternative CA certificate content in PEM format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#trusted_ca KubernetesCluster#trusted_ca}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "trustedCa", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TrustedCa
        {
            get;
            set;
        }
    }
}
