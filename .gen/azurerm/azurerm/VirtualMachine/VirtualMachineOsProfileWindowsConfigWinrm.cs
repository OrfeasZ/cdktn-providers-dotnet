using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachine.VirtualMachineOsProfileWindowsConfigWinrm")]
    public class VirtualMachineOsProfileWindowsConfigWinrm : azurerm.VirtualMachine.IVirtualMachineOsProfileWindowsConfigWinrm
    {
        /// <summary>The protocol of the listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#protocol VirtualMachine#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }

        /// <summary>The ID of the Key Vault Secret which contains the encrypted Certificate which should be installed on the Virtual Machine.</summary>
        /// <remarks>
        /// This certificate must also be specified in the <c>vault_certificates</c> block within the <c>os_profile_secrets</c> block.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_url VirtualMachine#certificate_url}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CertificateUrl
        {
            get;
            set;
        }
    }
}
