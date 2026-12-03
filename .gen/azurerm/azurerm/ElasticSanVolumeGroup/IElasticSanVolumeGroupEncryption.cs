using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ElasticSanVolumeGroup
{
    [JsiiInterface(nativeType: typeof(IElasticSanVolumeGroupEncryption), fullyQualifiedName: "azurerm.elasticSanVolumeGroup.ElasticSanVolumeGroupEncryption")]
    public interface IElasticSanVolumeGroupEncryption
    {
        /// <summary>The Key Vault Key URI for Customer Managed Key encryption, which can be either a full URI or a versionless URI.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume_group#key_vault_key_id ElasticSanVolumeGroup#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The ID of the User Assigned Identity used by this Elastic SAN Volume Group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume_group#user_assigned_identity_id ElasticSanVolumeGroup#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserAssignedIdentityId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IElasticSanVolumeGroupEncryption), fullyQualifiedName: "azurerm.elasticSanVolumeGroup.ElasticSanVolumeGroupEncryption")]
        internal sealed class _Proxy : DeputyBase, azurerm.ElasticSanVolumeGroup.IElasticSanVolumeGroupEncryption
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Key Vault Key URI for Customer Managed Key encryption, which can be either a full URI or a versionless URI.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume_group#key_vault_key_id ElasticSanVolumeGroup#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the User Assigned Identity used by this Elastic SAN Volume Group.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume_group#user_assigned_identity_id ElasticSanVolumeGroup#user_assigned_identity_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserAssignedIdentityId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
