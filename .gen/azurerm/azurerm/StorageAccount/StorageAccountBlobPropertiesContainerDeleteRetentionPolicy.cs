using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiByValue(fqn: "azurerm.storageAccount.StorageAccountBlobPropertiesContainerDeleteRetentionPolicy")]
    public class StorageAccountBlobPropertiesContainerDeleteRetentionPolicy : azurerm.StorageAccount.IStorageAccountBlobPropertiesContainerDeleteRetentionPolicy
    {
        /// <summary>The number of days that the container should be retained, between `1` and `365` days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Days
        {
            get;
            set;
        }
    }
}
