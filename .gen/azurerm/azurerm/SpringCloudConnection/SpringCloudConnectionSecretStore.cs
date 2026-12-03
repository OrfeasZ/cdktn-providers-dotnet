using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudConnection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.springCloudConnection.SpringCloudConnectionSecretStore")]
    public class SpringCloudConnectionSecretStore : azurerm.SpringCloudConnection.ISpringCloudConnectionSecretStore
    {
        /// <summary>The Key Vault ID to store secret.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_connection#key_vault_id SpringCloudConnection#key_vault_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultId
        {
            get;
            set;
        }
    }
}
