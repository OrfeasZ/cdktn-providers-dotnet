using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CognitiveAccount
{
    [JsiiInterface(nativeType: typeof(ICognitiveAccountCustomerManagedKey), fullyQualifiedName: "azurerm.cognitiveAccount.CognitiveAccountCustomerManagedKey")]
    public interface ICognitiveAccountCustomerManagedKey
    {
        /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Cognitive Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cognitive_account#key_vault_key_id CognitiveAccount#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The Client ID of the User Assigned Identity that has access to the key.</summary>
        /// <remarks>
        /// This property only needs to be specified when there're multiple identities attached to the Cognitive Account.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cognitive_account#identity_client_id CognitiveAccount#identity_client_id}
        /// </remarks>
        [JsiiProperty(name: "identityClientId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? IdentityClientId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICognitiveAccountCustomerManagedKey), fullyQualifiedName: "azurerm.cognitiveAccount.CognitiveAccountCustomerManagedKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.CognitiveAccount.ICognitiveAccountCustomerManagedKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Cognitive Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cognitive_account#key_vault_key_id CognitiveAccount#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Client ID of the User Assigned Identity that has access to the key.</summary>
            /// <remarks>
            /// This property only needs to be specified when there're multiple identities attached to the Cognitive Account.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cognitive_account#identity_client_id CognitiveAccount#identity_client_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "identityClientId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? IdentityClientId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
