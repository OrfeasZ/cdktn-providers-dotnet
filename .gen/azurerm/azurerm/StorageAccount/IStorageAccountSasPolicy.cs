using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountSasPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountSasPolicy")]
    public interface IStorageAccountSasPolicy
    {
        /// <summary>The SAS expiration period in format of `DD.HH:MM:SS`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_period StorageAccount#expiration_period}
        /// </remarks>
        [JsiiProperty(name: "expirationPeriod", typeJson: "{\"primitive\":\"string\"}")]
        string ExpirationPeriod
        {
            get;
        }

        /// <summary>The SAS expiration action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_action StorageAccount#expiration_action}
        /// </remarks>
        [JsiiProperty(name: "expirationAction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExpirationAction
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountSasPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountSasPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountSasPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The SAS expiration period in format of `DD.HH:MM:SS`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_period StorageAccount#expiration_period}
            /// </remarks>
            [JsiiProperty(name: "expirationPeriod", typeJson: "{\"primitive\":\"string\"}")]
            public string ExpirationPeriod
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The SAS expiration action.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#expiration_action StorageAccount#expiration_action}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expirationAction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExpirationAction
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
