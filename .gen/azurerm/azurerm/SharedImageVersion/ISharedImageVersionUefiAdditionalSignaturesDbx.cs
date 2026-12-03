using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SharedImageVersion
{
    [JsiiInterface(nativeType: typeof(ISharedImageVersionUefiAdditionalSignaturesDbx), fullyQualifiedName: "azurerm.sharedImageVersion.SharedImageVersionUefiAdditionalSignaturesDbx")]
    public interface ISharedImageVersionUefiAdditionalSignaturesDbx
    {
        /// <summary>The type of key signature.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#type SharedImageVersion#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        /// <summary>A list of Base64-encoded values for this key.</summary>
        /// <remarks>
        /// For <c>x509</c> keys this is the DER-encoded certificate, for <c>sha256</c> keys this is the hash.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#values_base64 SharedImageVersion#values_base64}
        /// </remarks>
        [JsiiProperty(name: "valuesBase64", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] ValuesBase64
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISharedImageVersionUefiAdditionalSignaturesDbx), fullyQualifiedName: "azurerm.sharedImageVersion.SharedImageVersionUefiAdditionalSignaturesDbx")]
        internal sealed class _Proxy : DeputyBase, azurerm.SharedImageVersion.ISharedImageVersionUefiAdditionalSignaturesDbx
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The type of key signature.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#type SharedImageVersion#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of Base64-encoded values for this key.</summary>
            /// <remarks>
            /// For <c>x509</c> keys this is the DER-encoded certificate, for <c>sha256</c> keys this is the hash.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_version#values_base64 SharedImageVersion#values_base64}
            /// </remarks>
            [JsiiProperty(name: "valuesBase64", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] ValuesBase64
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
