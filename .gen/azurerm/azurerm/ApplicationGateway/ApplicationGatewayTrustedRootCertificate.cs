using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayTrustedRootCertificate")]
    public class ApplicationGatewayTrustedRootCertificate : azurerm.ApplicationGateway.IApplicationGatewayTrustedRootCertificate
    {
        /// <summary>The Name of the Trusted Root Certificate to use.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The contents of the Trusted Root Certificate which should be used.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#data ApplicationGateway#data}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "data", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Data
        {
            get;
            set;
        }

        /// <summary>The Secret ID of the (base-64 encoded unencrypted PFX) `Secret` or `Certificate` object stored in Azure KeyVault.</summary>
        /// <remarks>
        /// You need to enable soft delete for the Key Vault to use this feature.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#key_vault_secret_id ApplicationGateway#key_vault_secret_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "keyVaultSecretId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? KeyVaultSecretId
        {
            get;
            set;
        }
    }
}
