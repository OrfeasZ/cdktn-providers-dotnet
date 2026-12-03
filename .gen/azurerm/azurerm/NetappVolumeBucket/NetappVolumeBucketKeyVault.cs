using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolumeBucket
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.netappVolumeBucket.NetappVolumeBucketKeyVault")]
    public class NetappVolumeBucketKeyVault : azurerm.NetappVolumeBucket.INetappVolumeBucketKeyVault
    {
        /// <summary>The URI of the Azure Key Vault that stores the bucket server certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#certificate_key_vault_uri NetappVolumeBucket#certificate_key_vault_uri}
        /// </remarks>
        [JsiiProperty(name: "certificateKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
        public string CertificateKeyVaultUri
        {
            get;
            set;
        }

        /// <summary>The name of the certificate object inside the Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#certificate_name NetappVolumeBucket#certificate_name}
        /// </remarks>
        [JsiiProperty(name: "certificateName", typeJson: "{\"primitive\":\"string\"}")]
        public string CertificateName
        {
            get;
            set;
        }

        /// <summary>The URI of the Azure Key Vault used to store the generated bucket access and secret keys.</summary>
        /// <remarks>
        /// May be the same vault as <c>certificate_key_vault_uri</c> but the documentation recommends using two separate vaults.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#credentials_key_vault_uri NetappVolumeBucket#credentials_key_vault_uri}
        /// </remarks>
        [JsiiProperty(name: "credentialsKeyVaultUri", typeJson: "{\"primitive\":\"string\"}")]
        public string CredentialsKeyVaultUri
        {
            get;
            set;
        }

        /// <summary>The name of the secret in `credentials_key_vault_uri` that stores the generated bucket credentials.</summary>
        /// <remarks>
        /// The Key Vault Secret value is a JSON document with <c>access_key_id</c> and <c>secret_access_key</c> properties.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#credentials_secret_name NetappVolumeBucket#credentials_secret_name}
        /// </remarks>
        [JsiiProperty(name: "credentialsSecretName", typeJson: "{\"primitive\":\"string\"}")]
        public string CredentialsSecretName
        {
            get;
            set;
        }
    }
}
