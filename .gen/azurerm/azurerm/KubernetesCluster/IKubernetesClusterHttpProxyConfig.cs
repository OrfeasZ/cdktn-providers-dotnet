using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterHttpProxyConfig), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterHttpProxyConfig")]
    public interface IKubernetesClusterHttpProxyConfig
    {
        /// <summary>The proxy address to be used when communicating over HTTP.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#http_proxy KubernetesCluster#http_proxy}
        /// </remarks>
        [JsiiProperty(name: "httpProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpProxy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The proxy address to be used when communicating over HTTPS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#https_proxy KubernetesCluster#https_proxy}
        /// </remarks>
        [JsiiProperty(name: "httpsProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpsProxy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The list of domains that will not use the proxy for communication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#no_proxy KubernetesCluster#no_proxy}
        /// </remarks>
        [JsiiProperty(name: "noProxy", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? NoProxy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The base64 encoded alternative CA certificate content in PEM format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#trusted_ca KubernetesCluster#trusted_ca}
        /// </remarks>
        [JsiiProperty(name: "trustedCa", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TrustedCa
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterHttpProxyConfig), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterHttpProxyConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterHttpProxyConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The proxy address to be used when communicating over HTTP.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#http_proxy KubernetesCluster#http_proxy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpProxy
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The proxy address to be used when communicating over HTTPS.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#https_proxy KubernetesCluster#https_proxy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpsProxy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpsProxy
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The list of domains that will not use the proxy for communication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#no_proxy KubernetesCluster#no_proxy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "noProxy", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? NoProxy
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The base64 encoded alternative CA certificate content in PEM format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#trusted_ca KubernetesCluster#trusted_ca}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "trustedCa", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TrustedCa
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
