using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountCustomerManagedKey), fullyQualifiedName: "azurerm.storageAccount.StorageAccountCustomerManagedKey")]
    public interface IStorageAccountCustomerManagedKey
    {
        /// <summary>The ID of the Key Vault Key, supplying a version-less key ID will enable auto-rotation of this key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#key_vault_key_id StorageAccount#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The ID of a User Assigned Identity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#user_assigned_identity_id StorageAccount#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
        string UserAssignedIdentityId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountCustomerManagedKey), fullyQualifiedName: "azurerm.storageAccount.StorageAccountCustomerManagedKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountCustomerManagedKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Key Vault Key, supplying a version-less key ID will enable auto-rotation of this key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#key_vault_key_id StorageAccount#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of a User Assigned Identity.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#user_assigned_identity_id StorageAccount#user_assigned_identity_id}
            /// </remarks>
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
            public string UserAssignedIdentityId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
