using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedDisk
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.managedDisk.ManagedDiskEncryptionSettingsDiskEncryptionKey")]
    public class ManagedDiskEncryptionSettingsDiskEncryptionKey : azurerm.ManagedDisk.IManagedDiskEncryptionSettingsDiskEncryptionKey
    {
        /// <summary>The URL to the Key Vault Secret used as the Disk Encryption Key.</summary>
        /// <remarks>
        /// This can be found as <c>id</c> on the <c>azurerm_key_vault_secret</c> resource.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#secret_url ManagedDisk#secret_url}
        /// </remarks>
        [JsiiProperty(name: "secretUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string SecretUrl
        {
            get;
            set;
        }

        /// <summary>The ID of the source Key Vault. This can be found as `id` on the `azurerm_key_vault` resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_disk#source_vault_id ManagedDisk#source_vault_id}
        /// </remarks>
        [JsiiProperty(name: "sourceVaultId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceVaultId
        {
            get;
            set;
        }
    }
}
