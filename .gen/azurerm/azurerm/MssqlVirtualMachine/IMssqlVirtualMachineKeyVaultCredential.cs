using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IMssqlVirtualMachineKeyVaultCredential), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineKeyVaultCredential")]
    public interface IMssqlVirtualMachineKeyVaultCredential
    {
        /// <summary>The Azure Key Vault URL.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#key_vault_url MssqlVirtualMachine#key_vault_url}
        /// </remarks>
        [JsiiProperty(name: "keyVaultUrl", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultUrl
        {
            get;
        }

        /// <summary>The credential name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#name MssqlVirtualMachine#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Service Principal name to access Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_name MssqlVirtualMachine#service_principal_name}
        /// </remarks>
        [JsiiProperty(name: "servicePrincipalName", typeJson: "{\"primitive\":\"string\"}")]
        string ServicePrincipalName
        {
            get;
        }

        /// <summary>The Service Principal name secret to access Key Vault.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_secret MssqlVirtualMachine#service_principal_secret}
        /// </remarks>
        [JsiiProperty(name: "servicePrincipalSecret", typeJson: "{\"primitive\":\"string\"}")]
        string ServicePrincipalSecret
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlVirtualMachineKeyVaultCredential), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineKeyVaultCredential")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlVirtualMachine.IMssqlVirtualMachineKeyVaultCredential
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Key Vault URL.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#key_vault_url MssqlVirtualMachine#key_vault_url}
            /// </remarks>
            [JsiiProperty(name: "keyVaultUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The credential name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#name MssqlVirtualMachine#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Service Principal name to access Key Vault.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_name MssqlVirtualMachine#service_principal_name}
            /// </remarks>
            [JsiiProperty(name: "servicePrincipalName", typeJson: "{\"primitive\":\"string\"}")]
            public string ServicePrincipalName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Service Principal name secret to access Key Vault.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#service_principal_secret MssqlVirtualMachine#service_principal_secret}
            /// </remarks>
            [JsiiProperty(name: "servicePrincipalSecret", typeJson: "{\"primitive\":\"string\"}")]
            public string ServicePrincipalSecret
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
