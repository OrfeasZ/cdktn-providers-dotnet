using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultKey
{
    [JsiiByValue(fqn: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicy")]
    public class KeyVaultKeyRotationPolicy : azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicy
    {
        /// <summary>automatic block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#automatic KeyVaultKey#automatic}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "automatic", typeJson: "{\"fqn\":\"azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic\"}", isOptional: true)]
        public azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic? Automatic
        {
            get;
            set;
        }

        /// <summary>Expire a Key Vault Key after given duration as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#expire_after KeyVaultKey#expire_after}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "expireAfter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ExpireAfter
        {
            get;
            set;
        }

        /// <summary>Notify at a given duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#notify_before_expiry KeyVaultKey#notify_before_expiry}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "notifyBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NotifyBeforeExpiry
        {
            get;
            set;
        }
    }
}
