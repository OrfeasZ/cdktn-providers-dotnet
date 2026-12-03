using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterReverseProxyCertificateCommonNames), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterReverseProxyCertificateCommonNames")]
    public interface IServiceFabricClusterReverseProxyCertificateCommonNames
    {
        /// <summary>common_names block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#common_names ServiceFabricCluster#common_names}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ServiceFabricCluster.IServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "commonNames", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames\"},\"kind\":\"array\"}}]}}")]
        object CommonNames
        {
            get;
        }

        /// <summary>The X509 Store where the Certificate Exists, such as `My`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#x509_store_name ServiceFabricCluster#x509_store_name}
        /// </remarks>
        [JsiiProperty(name: "x509StoreName", typeJson: "{\"primitive\":\"string\"}")]
        string X509StoreName
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterReverseProxyCertificateCommonNames), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterReverseProxyCertificateCommonNames")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterReverseProxyCertificateCommonNames
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>common_names block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#common_names ServiceFabricCluster#common_names}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ServiceFabricCluster.IServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "commonNames", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterReverseProxyCertificateCommonNamesCommonNames\"},\"kind\":\"array\"}}]}}")]
            public object CommonNames
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The X509 Store where the Certificate Exists, such as `My`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#x509_store_name ServiceFabricCluster#x509_store_name}
            /// </remarks>
            [JsiiProperty(name: "x509StoreName", typeJson: "{\"primitive\":\"string\"}")]
            public string X509StoreName
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
