using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryCredentialSet
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerRegistryCredentialSet.ContainerRegistryCredentialSetAuthenticationCredentials")]
    public class ContainerRegistryCredentialSetAuthenticationCredentials : azurerm.ContainerRegistryCredentialSet.IContainerRegistryCredentialSetAuthenticationCredentials
    {
        /// <summary>The URI of the secret containing the password in a Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_credential_set#password_secret_id ContainerRegistryCredentialSet#password_secret_id}
        /// </remarks>
        [JsiiProperty(name: "passwordSecretId", typeJson: "{\"primitive\":\"string\"}")]
        public string PasswordSecretId
        {
            get;
            set;
        }

        /// <summary>The URI of the secret containing the username in a Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_credential_set#username_secret_id ContainerRegistryCredentialSet#username_secret_id}
        /// </remarks>
        [JsiiProperty(name: "usernameSecretId", typeJson: "{\"primitive\":\"string\"}")]
        public string UsernameSecretId
        {
            get;
            set;
        }
    }
}
