using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineKeyVaultCredential")]
    public class MssqlVirtualMachineKeyVaultCredential : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineKeyVaultCredential
    {
        /// <summary>The Azure Key Vault URL.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#key_vault_url MssqlVirtualMachine#key_vault_url}
        /// </remarks>
        [JsiiProperty(name: "keyVaultUrl", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultUrl
        {
            get;
            set;
        }

        /// <summary>The credential name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#name MssqlVirtualMachine#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The Service Principal name to access Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_name MssqlVirtualMachine#service_principal_name}
        /// </remarks>
        [JsiiProperty(name: "servicePrincipalName", typeJson: "{\"primitive\":\"string\"}")]
        public string ServicePrincipalName
        {
            get;
            set;
        }

        /// <summary>The Service Principal name secret to access Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_secret MssqlVirtualMachine#service_principal_secret}
        /// </remarks>
        [JsiiProperty(name: "servicePrincipalSecret", typeJson: "{\"primitive\":\"string\"}")]
        public string ServicePrincipalSecret
        {
            get;
            set;
        }
    }
}
