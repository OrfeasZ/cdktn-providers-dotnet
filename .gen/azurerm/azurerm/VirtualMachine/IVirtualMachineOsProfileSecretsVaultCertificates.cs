using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineOsProfileSecretsVaultCertificates), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileSecretsVaultCertificates")]
    public interface IVirtualMachineOsProfileSecretsVaultCertificates
    {
        /// <summary>The ID of the Key Vault Secret.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_url VirtualMachine#certificate_url}
        /// </remarks>
        [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}")]
        string CertificateUrl
        {
            get;
        }

        /// <summary>The certificate store on the Virtual Machine where the certificate should be added to, such as `My`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_store VirtualMachine#certificate_store}
        /// </remarks>
        [JsiiProperty(name: "certificateStore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CertificateStore
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineOsProfileSecretsVaultCertificates), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileSecretsVaultCertificates")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachine.IVirtualMachineOsProfileSecretsVaultCertificates
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Key Vault Secret.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_url VirtualMachine#certificate_url}
            /// </remarks>
            [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string CertificateUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The certificate store on the Virtual Machine where the certificate should be added to, such as `My`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_store VirtualMachine#certificate_store}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "certificateStore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CertificateStore
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
