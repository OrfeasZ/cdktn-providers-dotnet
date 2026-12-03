using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineOsProfileWindowsConfigWinrm), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileWindowsConfigWinrm")]
    public interface IVirtualMachineOsProfileWindowsConfigWinrm
    {
        /// <summary>The protocol of the listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#protocol VirtualMachine#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        string Protocol
        {
            get;
        }

        /// <summary>The ID of the Key Vault Secret which contains the encrypted Certificate which should be installed on the Virtual Machine.</summary>
        /// <remarks>
        /// This certificate must also be specified in the <c>vault_certificates</c> block within the <c>os_profile_secrets</c> block.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#certificate_url VirtualMachine#certificate_url}
        /// </remarks>
        [JsiiProperty(name: "certificateUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CertificateUrl
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineOsProfileWindowsConfigWinrm), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineOsProfileWindowsConfigWinrm")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachine.IVirtualMachineOsProfileWindowsConfigWinrm
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The protocol of the listener.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#protocol VirtualMachine#protocol}
            /// </remarks>
            [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
            public string Protocol
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
