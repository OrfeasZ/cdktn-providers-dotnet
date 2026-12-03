using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudConnection
{
    [JsiiInterface(nativeType: typeof(ISpringCloudConnectionSecretStore), fullyQualifiedName: "azurerm.springCloudConnection.SpringCloudConnectionSecretStore")]
    public interface ISpringCloudConnectionSecretStore
    {
        /// <summary>The Key Vault ID to store secret.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_connection#key_vault_id SpringCloudConnection#key_vault_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISpringCloudConnectionSecretStore), fullyQualifiedName: "azurerm.springCloudConnection.SpringCloudConnectionSecretStore")]
        internal sealed class _Proxy : DeputyBase, azurerm.SpringCloudConnection.ISpringCloudConnectionSecretStore
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Key Vault ID to store secret.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_connection#key_vault_id SpringCloudConnection#key_vault_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
