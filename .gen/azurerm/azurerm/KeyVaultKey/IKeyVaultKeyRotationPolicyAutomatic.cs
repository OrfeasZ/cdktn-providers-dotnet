using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultKey
{
    [JsiiInterface(nativeType: typeof(IKeyVaultKeyRotationPolicyAutomatic), fullyQualifiedName: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic")]
    public interface IKeyVaultKeyRotationPolicyAutomatic
    {
        /// <summary>Rotate automatically at a duration after create as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_after_creation KeyVaultKey#time_after_creation}
        /// </remarks>
        [JsiiProperty(name: "timeAfterCreation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TimeAfterCreation
        {
            get
            {
                return null;
            }
        }

        /// <summary>Rotate automatically at a duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_before_expiry KeyVaultKey#time_before_expiry}
        /// </remarks>
        [JsiiProperty(name: "timeBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TimeBeforeExpiry
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKeyVaultKeyRotationPolicyAutomatic), fullyQualifiedName: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic")]
        internal sealed class _Proxy : DeputyBase, azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Rotate automatically at a duration after create as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_after_creation KeyVaultKey#time_after_creation}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeAfterCreation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TimeAfterCreation
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Rotate automatically at a duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#time_before_expiry KeyVaultKey#time_before_expiry}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TimeBeforeExpiry
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
