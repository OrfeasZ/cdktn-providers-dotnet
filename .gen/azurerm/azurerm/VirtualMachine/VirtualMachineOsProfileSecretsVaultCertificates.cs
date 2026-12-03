using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachine.VirtualMachineOsProfileSecretsVaultCertificates")]
    public class VirtualMachineOsProfileSecretsVaultCertificates : azurerm.VirtualMachine.IVirtualMachineOsProfileSecretsVaultCertificates
    {
        /// <summary>The ID of the Key Vault Secret.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_url VirtualMachine#certificate_url}
        /// </remarks>
        [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string CertificateUrl
        {
            get;
            set;
        }

        /// <summary>The certificate store on the Virtual Machine where the certificate should be added to, such as `My`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_store VirtualMachine#certificate_store}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificateStore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CertificateStore
        {
            get;
            set;
        }
    }
}
