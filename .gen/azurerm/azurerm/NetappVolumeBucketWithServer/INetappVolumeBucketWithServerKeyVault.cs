using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolumeBucketWithServer
{
    [JsiiInterface(nativeType: typeof(INetappVolumeBucketWithServerKeyVault), fullyQualifiedName: "azurerm.netappVolumeBucketWithServer.NetappVolumeBucketWithServerKeyVault")]
    public interface INetappVolumeBucketWithServerKeyVault
    {
        /// <summary>The URI of the Azure Key Vault that stores the bucket server certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#certificate_key_vault_uri NetappVolumeBucketWithServer#certificate_key_vault_uri}
        /// </remarks>
        [JsiiProperty(name: "certificateKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
        string CertificateKeyVaultUri
        {
            get;
        }

        /// <summary>The name of the certificate object inside the Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#certificate_name NetappVolumeBucketWithServer#certificate_name}
        /// </remarks>
        [JsiiProperty(name: "certificateName", typeJson: "{\"primitive\":\"string\"}")]
        string CertificateName
        {
            get;
        }

        /// <summary>The URI of the Azure Key Vault used to store the generated bucket access and secret keys.</summary>
        /// <remarks>
        /// May be the same vault as <c>certificate_key_vault_uri</c> but the documentation recommends using two separate vaults.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#credentials_key_vault_uri NetappVolumeBucketWithServer#credentials_key_vault_uri}
        /// </remarks>
        [JsiiProperty(name: "credentialsKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
        string CredentialsKeyVaultUri
        {
            get;
        }

        /// <summary>The name of the secret in `credentials_key_vault_uri` that stores the generated bucket credentials.</summary>
        /// <remarks>
        /// The Key Vault Secret value is a JSON document with <c>access_key_id</c> and <c>secret_access_key</c> properties.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#credentials_secret_name NetappVolumeBucketWithServer#credentials_secret_name}
        /// </remarks>
        [JsiiProperty(name: "credentialsSecretName", typeJson: "{\"primitive\":\"string\"}")]
        string CredentialsSecretName
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetappVolumeBucketWithServerKeyVault), fullyQualifiedName: "azurerm.netappVolumeBucketWithServer.NetappVolumeBucketWithServerKeyVault")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetappVolumeBucketWithServer.INetappVolumeBucketWithServerKeyVault
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The URI of the Azure Key Vault that stores the bucket server certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#certificate_key_vault_uri NetappVolumeBucketWithServer#certificate_key_vault_uri}
            /// </remarks>
            [JsiiProperty(name: "certificateKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
            public string CertificateKeyVaultUri
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the certificate object inside the Key Vault.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#certificate_name NetappVolumeBucketWithServer#certificate_name}
            /// </remarks>
            [JsiiProperty(name: "certificateName", typeJson: "{\"primitive\":\"string\"}")]
            public string CertificateName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The URI of the Azure Key Vault used to store the generated bucket access and secret keys.</summary>
            /// <remarks>
            /// May be the same vault as <c>certificate_key_vault_uri</c> but the documentation recommends using two separate vaults.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#credentials_key_vault_uri NetappVolumeBucketWithServer#credentials_key_vault_uri}
            /// </remarks>
            [JsiiProperty(name: "credentialsKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
            public string CredentialsKeyVaultUri
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the secret in `credentials_key_vault_uri` that stores the generated bucket credentials.</summary>
            /// <remarks>
            /// The Key Vault Secret value is a JSON document with <c>access_key_id</c> and <c>secret_access_key</c> properties.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#credentials_secret_name NetappVolumeBucketWithServer#credentials_secret_name}
            /// </remarks>
            [JsiiProperty(name: "credentialsSecretName", typeJson: "{\"primitive\":\"string\"}")]
            public string CredentialsSecretName
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
