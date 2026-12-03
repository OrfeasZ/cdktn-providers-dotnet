using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountBlobPropertiesContainerDeleteRetentionPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountBlobPropertiesContainerDeleteRetentionPolicy")]
    public interface IStorageAccountBlobPropertiesContainerDeleteRetentionPolicy
    {
        /// <summary>The number of days that the container should be retained, between `1` and `365` days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
        /// </remarks>
        [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Days
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountBlobPropertiesContainerDeleteRetentionPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountBlobPropertiesContainerDeleteRetentionPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountBlobPropertiesContainerDeleteRetentionPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of days that the container should be retained, between `1` and `365` days.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Days
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
