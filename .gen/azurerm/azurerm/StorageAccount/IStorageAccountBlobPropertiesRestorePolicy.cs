using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountBlobPropertiesRestorePolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountBlobPropertiesRestorePolicy")]
    public interface IStorageAccountBlobPropertiesRestorePolicy
    {
        /// <summary>The number of days that the blob can be restored, between `1` and `365` days.</summary>
        /// <remarks>
        /// This must be less than the <c>days</c> specified for <c>delete_retention_policy</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
        /// </remarks>
        [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}")]
        double Days
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountBlobPropertiesRestorePolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountBlobPropertiesRestorePolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountBlobPropertiesRestorePolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of days that the blob can be restored, between `1` and `365` days.</summary>
            /// <remarks>
            /// This must be less than the <c>days</c> specified for <c>delete_retention_policy</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#days StorageAccount#days}
            /// </remarks>
            [JsiiProperty(name: "days", typeJson: "{\"primitive\":\"number\"}")]
            public double Days
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
