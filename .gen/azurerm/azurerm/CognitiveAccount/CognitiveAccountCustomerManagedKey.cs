using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CognitiveAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cognitiveAccount.CognitiveAccountCustomerManagedKey")]
    public class CognitiveAccountCustomerManagedKey : azurerm.CognitiveAccount.ICognitiveAccountCustomerManagedKey
    {
        /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Cognitive Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cognitive_account#key_vault_key_id CognitiveAccount#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultKeyId
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
