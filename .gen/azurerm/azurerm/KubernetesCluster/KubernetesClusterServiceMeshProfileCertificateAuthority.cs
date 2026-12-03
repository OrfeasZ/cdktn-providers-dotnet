using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterServiceMeshProfileCertificateAuthority")]
    public class KubernetesClusterServiceMeshProfileCertificateAuthority : azurerm.KubernetesCluster.IKubernetesClusterServiceMeshProfileCertificateAuthority
    {
        /// <summary>The certificate chain object name in Azure Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#cert_chain_object_name KubernetesCluster#cert_chain_object_name}
        /// </remarks>
        [JsiiProperty(name: "certChainObjectName", typeJson: "{\"primitive\":\"string\"}")]
        public string CertChainObjectName
        {
            get;
            set;
        }

        /// <summary>The intermediate certificate object name in Azure Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#cert_object_name KubernetesCluster#cert_object_name}
        /// </remarks>
        [JsiiProperty(name: "certObjectName", typeJson: "{\"primitive\":\"string\"}")]
        public string CertObjectName
        {
            get;
            set;
        }

        /// <summary>The intermediate certificate private key object name in Azure Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_object_name KubernetesCluster#key_object_name}
        /// </remarks>
        [JsiiProperty(name: "keyObjectName", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyObjectName
        {
            get;
            set;
        }

        /// <summary>The ID of the Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_id KubernetesCluster#key_vault_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultId
        {
            get;
            set;
        }

        /// <summary>The root certificate object name in Azure Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#root_cert_object_name KubernetesCluster#root_cert_object_name}
        /// </remarks>
        [JsiiProperty(name: "rootCertObjectName", typeJson: "{\"primitive\":\"string\"}")]
        public string RootCertObjectName
        {
            get;
            set;
        }
    }
}
