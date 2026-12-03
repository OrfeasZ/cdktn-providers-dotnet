using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultCertificate
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.keyVaultCertificate.KeyVaultCertificateCertificate")]
    public class KeyVaultCertificateCertificate : azurerm.KeyVaultCertificate.IKeyVaultCertificateCertificate
    {
        /// <summary>The base64-encoded certificate contents.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#contents KeyVaultCertificate#contents}
        /// </remarks>
        [JsiiProperty(name: "contents", typeJson: "{\"primitive\":\"string\"}")]
        public string Contents
        {
            get;
            set;
        }

        /// <summary>The password associated with the certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#password KeyVaultCertificate#password}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Password
        {
            get;
            set;
        }
    }
}
