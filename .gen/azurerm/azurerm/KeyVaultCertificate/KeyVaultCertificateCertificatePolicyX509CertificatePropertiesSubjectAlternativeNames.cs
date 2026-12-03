using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultCertificate
{
    [JsiiByValue(fqn: "azurerm.keyVaultCertificate.KeyVaultCertificateCertificatePolicyX509CertificatePropertiesSubjectAlternativeNames")]
    public class KeyVaultCertificateCertificatePolicyX509CertificatePropertiesSubjectAlternativeNames : azurerm.KeyVaultCertificate.IKeyVaultCertificateCertificatePolicyX509CertificatePropertiesSubjectAlternativeNames
    {
        /// <summary>A list of alternative DNS names (FQDNs) identified by the Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#dns_names KeyVaultCertificate#dns_names}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dnsNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? DnsNames
        {
            get;
            set;
        }

        /// <summary>A list of email addresses identified by this Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#emails KeyVaultCertificate#emails}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "emails", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Emails
        {
            get;
            set;
        }

        /// <summary>A list of User Principal Names identified by the Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#upns KeyVaultCertificate#upns}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "upns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Upns
        {
            get;
            set;
        }
    }
}
