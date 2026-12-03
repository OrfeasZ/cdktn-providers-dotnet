using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnEndpointCustomDomain
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cdnEndpointCustomDomain.CdnEndpointCustomDomainUserManagedHttps")]
    public class CdnEndpointCustomDomainUserManagedHttps : azurerm.CdnEndpointCustomDomain.ICdnEndpointCustomDomainUserManagedHttps
    {
        /// <summary>The ID of the Key Vault Secret that contains the HTTPS certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint_custom_domain#key_vault_secret_id CdnEndpointCustomDomain#key_vault_secret_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultSecretId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultSecretId
        {
            get;
            set;
        }

        /// <summary>The minimum TLS protocol version that is used for HTTPS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint_custom_domain#tls_version CdnEndpointCustomDomain#tls_version}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tlsVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TlsVersion
        {
            get;
            set;
        }
    }
}
