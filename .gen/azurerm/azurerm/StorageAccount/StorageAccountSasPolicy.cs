using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageAccount.StorageAccountSasPolicy")]
    public class StorageAccountSasPolicy : azurerm.StorageAccount.IStorageAccountSasPolicy
    {
        /// <summary>The SAS expiration period in format of `DD.HH:MM:SS`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_period StorageAccount#expiration_period}
        /// </remarks>
        [JsiiProperty(name: "expirationPeriod", typeJson: "{\"primitive\":\"string\"}")]
        public string ExpirationPeriod
        {
            get;
            set;
        }

        /// <summary>The SAS expiration action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_action StorageAccount#expiration_action}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "expirationAction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ExpirationAction
        {
            get;
            set;
        }
    }
}
