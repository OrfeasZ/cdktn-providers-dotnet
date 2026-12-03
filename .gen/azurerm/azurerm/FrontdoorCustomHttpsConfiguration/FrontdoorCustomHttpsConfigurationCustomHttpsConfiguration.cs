using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FrontdoorCustomHttpsConfiguration
{
    [JsiiByValue(fqn: "azurerm.frontdoorCustomHttpsConfiguration.FrontdoorCustomHttpsConfigurationCustomHttpsConfiguration")]
    public class FrontdoorCustomHttpsConfigurationCustomHttpsConfiguration : azurerm.FrontdoorCustomHttpsConfiguration.IFrontdoorCustomHttpsConfigurationCustomHttpsConfiguration
    {
        /// <summary>The name of the Key Vault Secret representing the full certificate PFX.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_custom_https_configuration#azure_key_vault_certificate_secret_name FrontdoorCustomHttpsConfiguration#azure_key_vault_certificate_secret_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "azureKeyVaultCertificateSecretName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AzureKeyVaultCertificateSecretName
        {
            get;
            set;
        }

        /// <summary>The version of the Key Vault Secret representing the full certificate PFX.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_custom_https_configuration#azure_key_vault_certificate_secret_version FrontdoorCustomHttpsConfiguration#azure_key_vault_certificate_secret_version}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "azureKeyVaultCertificateSecretVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AzureKeyVaultCertificateSecretVersion
        {
            get;
            set;
        }

        /// <summary>The ID of the Key Vault containing the SSL certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_custom_https_configuration#azure_key_vault_certificate_vault_id FrontdoorCustomHttpsConfiguration#azure_key_vault_certificate_vault_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "azureKeyVaultCertificateVaultId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AzureKeyVaultCertificateVaultId
        {
            get;
            set;
        }

        /// <summary>Certificate source to encrypt `HTTPS` traffic with.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_custom_https_configuration#certificate_source FrontdoorCustomHttpsConfiguration#certificate_source}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificateSource", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CertificateSource
        {
            get;
            set;
        }
    }
}
