using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineExtension
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualMachineExtension.VirtualMachineExtensionProtectedSettingsFromKeyVault")]
    public class VirtualMachineExtensionProtectedSettingsFromKeyVault : azurerm.VirtualMachineExtension.IVirtualMachineExtensionProtectedSettingsFromKeyVault
    {
        /// <summary>The URL to the Key Vault Secret which stores the protected settings.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_extension#secret_url VirtualMachineExtension#secret_url}
        /// </remarks>
        [JsiiProperty(name: "secretUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string SecretUrl
        {
            get;
            set;
        }

        /// <summary>The ID of the Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_extension#source_vault_id VirtualMachineExtension#source_vault_id}
        /// </remarks>
        [JsiiProperty(name: "sourceVaultId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceVaultId
        {
            get;
            set;
        }
    }
}
