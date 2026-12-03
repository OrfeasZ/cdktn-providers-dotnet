using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultKey
{
    [JsiiByValue(fqn: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic")]
    public class KeyVaultKeyRotationPolicyAutomatic : azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic
    {
        /// <summary>Rotate automatically at a duration after create as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_after_creation KeyVaultKey#time_after_creation}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeAfterCreation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TimeAfterCreation
        {
            get;
            set;
        }

        /// <summary>Rotate automatically at a duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_before_expiry KeyVaultKey#time_before_expiry}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TimeBeforeExpiry
        {
            get;
            set;
        }
    }
}
