using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultKey
{
    [JsiiInterface(nativeType: typeof(IKeyVaultKeyRotationPolicy), fullyQualifiedName: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicy")]
    public interface IKeyVaultKeyRotationPolicy
    {
        /// <summary>automatic block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#automatic KeyVaultKey#automatic}
        /// </remarks>
        [JsiiProperty(name: "automatic", typeJson: "{\"fqn\":\"azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic? Automatic
        {
            get
            {
                return null;
            }
        }

        /// <summary>Expire a Key Vault Key after given duration as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#expire_after KeyVaultKey#expire_after}
        /// </remarks>
        [JsiiProperty(name: "expireAfter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExpireAfter
        {
            get
            {
                return null;
            }
        }

        /// <summary>Notify at a given duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#notify_before_expiry KeyVaultKey#notify_before_expiry}
        /// </remarks>
        [JsiiProperty(name: "notifyBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NotifyBeforeExpiry
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKeyVaultKeyRotationPolicy), fullyQualifiedName: "azurerm.keyVaultKey.KeyVaultKeyRotationPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>automatic block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#automatic KeyVaultKey#automatic}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "automatic", typeJson: "{\"fqn\":\"azurerm.keyVaultKey.KeyVaultKeyRotationPolicyAutomatic\"}", isOptional: true)]
            public azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic? Automatic
            {
                get => GetInstanceProperty<azurerm.KeyVaultKey.IKeyVaultKeyRotationPolicyAutomatic?>();
            }

            /// <summary>Expire a Key Vault Key after given duration as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#expire_after KeyVaultKey#expire_after}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expireAfter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExpireAfter
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Notify at a given duration before expiry as an [ISO 8601 duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_key#notify_before_expiry KeyVaultKey#notify_before_expiry}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "notifyBeforeExpiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NotifyBeforeExpiry
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
