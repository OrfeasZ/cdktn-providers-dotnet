using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageAccount.StorageAccountBlobPropertiesRestorePolicy")]
    public class StorageAccountBlobPropertiesRestorePolicy : azurerm.StorageAccount.IStorageAccountBlobPropertiesRestorePolicy
    {
        /// <summary>The number of days that the blob can be restored, between `1` and `365` days.</summary>
        /// <remarks>
        /// This must be less than the <c>days</c> specified for <c>delete_retention_policy</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
        /// </remarks>
        [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}")]
        public double Days
        {
            get;
            set;
        }
    }
}
