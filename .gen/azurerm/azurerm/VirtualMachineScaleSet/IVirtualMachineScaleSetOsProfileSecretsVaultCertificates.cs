using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineScaleSet
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineScaleSetOsProfileSecretsVaultCertificates), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetOsProfileSecretsVaultCertificates")]
    public interface IVirtualMachineScaleSetOsProfileSecretsVaultCertificates
    {
        /// <summary>It is the Base64 encoding of a JSON Object which is encoded in UTF-8 of which the contents need to be `data`, `dataType` and `password`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#certificate_url VirtualMachineScaleSet#certificate_url}
        /// </remarks>
        [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}")]
        string CertificateUrl
        {
            get;
        }

        /// <summary>(Required, on windows machines) Specifies the certificate store on the Virtual Machine where the certificate should be added to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#certificate_store VirtualMachineScaleSet#certificate_store}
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

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineScaleSetOsProfileSecretsVaultCertificates), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetOsProfileSecretsVaultCertificates")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachineScaleSet.IVirtualMachineScaleSetOsProfileSecretsVaultCertificates
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>It is the Base64 encoding of a JSON Object which is encoded in UTF-8 of which the contents need to be `data`, `dataType` and `password`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#certificate_url VirtualMachineScaleSet#certificate_url}
            /// </remarks>
            [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string CertificateUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>(Required, on windows machines) Specifies the certificate store on the Virtual Machine where the certificate should be added to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#certificate_store VirtualMachineScaleSet#certificate_store}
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
