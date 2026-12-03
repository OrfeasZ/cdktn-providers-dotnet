using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AppServiceConnection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.appServiceConnection.AppServiceConnectionSecretStore")]
    public class AppServiceConnectionSecretStore : azurerm.AppServiceConnection.IAppServiceConnectionSecretStore
    {
        /// <summary>The Key Vault ID to store secret.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#key_vault_id AppServiceConnection#key_vault_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultId
        {
            get;
            set;
        }
    }
}
