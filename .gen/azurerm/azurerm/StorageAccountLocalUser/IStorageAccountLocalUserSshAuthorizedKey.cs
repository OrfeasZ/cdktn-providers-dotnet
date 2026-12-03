using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccountLocalUser
{
    [JsiiInterface(nativeType: typeof(IStorageAccountLocalUserSshAuthorizedKey), fullyQualifiedName: "azurerm.storageAccountLocalUser.StorageAccountLocalUserSshAuthorizedKey")]
    public interface IStorageAccountLocalUserSshAuthorizedKey
    {
        /// <summary>The public key value of this SSH authorized key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_local_user#key StorageAccountLocalUser#key}
        /// </remarks>
        [JsiiProperty(name: "key", typeJson: "{\"primitive\":\"string\"}")]
        string Key
        {
            get;
        }

        /// <summary>The description of this SSH authorized key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_local_user#description StorageAccountLocalUser#description}
        /// </remarks>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountLocalUserSshAuthorizedKey), fullyQualifiedName: "azurerm.storageAccountLocalUser.StorageAccountLocalUserSshAuthorizedKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccountLocalUser.IStorageAccountLocalUserSshAuthorizedKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The public key value of this SSH authorized key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_local_user#key StorageAccountLocalUser#key}
            /// </remarks>
            [JsiiProperty(name: "key", typeJson: "{\"primitive\":\"string\"}")]
            public string Key
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The description of this SSH authorized key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_local_user#description StorageAccountLocalUser#description}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
