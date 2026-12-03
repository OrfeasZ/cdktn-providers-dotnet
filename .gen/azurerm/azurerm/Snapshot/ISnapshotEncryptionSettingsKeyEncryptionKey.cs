using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Snapshot
{
    [JsiiInterface(nativeType: typeof(ISnapshotEncryptionSettingsKeyEncryptionKey), fullyQualifiedName: "azurerm.snapshot.SnapshotEncryptionSettingsKeyEncryptionKey")]
    public interface ISnapshotEncryptionSettingsKeyEncryptionKey
    {
        /// <summary>The URL to the Key Vault Key used as the Key Encryption Key.</summary>
        /// <remarks>
        /// This can be found as <c>id</c> on the <c>azurerm_key_vault_key</c> resource.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/snapshot#key_url Snapshot#key_url}
        /// </remarks>
        [JsiiProperty(name: "keyUrl", typeJson: "{\"primitive\":\"string\"}")]
        string KeyUrl
        {
            get;
        }

        /// <summary>The ID of the source Key Vault. This can be found as `id` on the `azurerm_key_vault` resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/snapshot#source_vault_id Snapshot#source_vault_id}
        /// </remarks>
        [JsiiProperty(name: "sourceVaultId", typeJson: "{\"primitive\":\"string\"}")]
        string SourceVaultId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISnapshotEncryptionSettingsKeyEncryptionKey), fullyQualifiedName: "azurerm.snapshot.SnapshotEncryptionSettingsKeyEncryptionKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.Snapshot.ISnapshotEncryptionSettingsKeyEncryptionKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The URL to the Key Vault Key used as the Key Encryption Key.</summary>
            /// <remarks>
            /// This can be found as <c>id</c> on the <c>azurerm_key_vault_key</c> resource.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/snapshot#key_url Snapshot#key_url}
            /// </remarks>
            [JsiiProperty(name: "keyUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the source Key Vault. This can be found as `id` on the `azurerm_key_vault` resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/snapshot#source_vault_id Snapshot#source_vault_id}
            /// </remarks>
            [JsiiProperty(name: "sourceVaultId", typeJson: "{\"primitive\":\"string\"}")]
            public string SourceVaultId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
