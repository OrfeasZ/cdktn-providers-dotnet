using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterKeyManagementService")]
    public class KubernetesClusterKeyManagementService : azurerm.KubernetesCluster.IKubernetesClusterKeyManagementService
    {
        /// <summary>Identifier of Azure Key Vault Key.</summary>
        /// <remarks>
        /// See <a href="https://learn.microsoft.com/azure/key-vault/general/about-keys-secrets-certificates#vault-name-and-object-name">key identifier format</a> for more details. A versioned key ID uses the legacy KMS experience, while a versionless key ID uses the new KMS experience with automatic key rotation. For more details, visit <a href="https://learn.microsoft.com/azure/aks/kms-data-encryption-concepts">KMS data encryption concepts</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_key_id KubernetesCluster#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultKeyId
        {
            get;
            set;
        }

        /// <summary>The ID of the Key Vault in which the key is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_id KubernetesCluster#key_vault_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? KeyVaultId
        {
            get;
            set;
        }

        /// <summary>Network access of the Key Vault.</summary>
        /// <remarks>
        /// <c>Public</c> means the Key Vault allows public access from all networks. <c>Private</c> means the Key Vault disables public access and enables Private Link.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_network_access KubernetesCluster#key_vault_network_access}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "keyVaultNetworkAccess", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? KeyVaultNetworkAccess
        {
            get;
            set;
        }
    }
}
