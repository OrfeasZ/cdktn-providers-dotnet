using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterKeyManagementService), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterKeyManagementService")]
    public interface IKubernetesClusterKeyManagementService
    {
        /// <summary>Identifier of Azure Key Vault Key.</summary>
        /// <remarks>
        /// See <a href="https://learn.microsoft.com/azure/key-vault/general/about-keys-secrets-certificates#vault-name-and-object-name">key identifier format</a> for more details. A versioned key ID uses the legacy KMS experience, while a versionless key ID uses the new KMS experience with automatic key rotation. For more details, visit <a href="https://learn.microsoft.com/azure/aks/kms-data-encryption-concepts">KMS data encryption concepts</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_key_id KubernetesCluster#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The ID of the Key Vault in which the key is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_id KubernetesCluster#key_vault_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? KeyVaultId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Network access of the Key Vault.</summary>
        /// <remarks>
        /// <c>Public</c> means the Key Vault allows public access from all networks. <c>Private</c> means the Key Vault disables public access and enables Private Link.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_network_access KubernetesCluster#key_vault_network_access}
        /// </remarks>
        [JsiiProperty(name: "keyVaultNetworkAccess", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? KeyVaultNetworkAccess
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterKeyManagementService), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterKeyManagementService")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterKeyManagementService
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Identifier of Azure Key Vault Key.</summary>
            /// <remarks>
            /// See <a href="https://learn.microsoft.com/azure/key-vault/general/about-keys-secrets-certificates#vault-name-and-object-name">key identifier format</a> for more details. A versioned key ID uses the legacy KMS experience, while a versionless key ID uses the new KMS experience with automatic key rotation. For more details, visit <a href="https://learn.microsoft.com/azure/aks/kms-data-encryption-concepts">KMS data encryption concepts</a>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_key_id KubernetesCluster#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the Key Vault in which the key is located.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#key_vault_id KubernetesCluster#key_vault_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? KeyVaultId
            {
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
