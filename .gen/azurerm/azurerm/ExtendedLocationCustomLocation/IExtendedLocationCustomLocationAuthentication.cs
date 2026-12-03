using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExtendedLocationCustomLocation
{
    [JsiiInterface(nativeType: typeof(IExtendedLocationCustomLocationAuthentication), fullyQualifiedName: "azurerm.extendedLocationCustomLocation.ExtendedLocationCustomLocationAuthentication")]
    public interface IExtendedLocationCustomLocationAuthentication
    {
        /// <summary>The value of authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#value ExtendedLocationCustomLocation#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        string Value
        {
            get;
        }

        /// <summary>The type of authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#type ExtendedLocationCustomLocation#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Type
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IExtendedLocationCustomLocationAuthentication), fullyQualifiedName: "azurerm.extendedLocationCustomLocation.ExtendedLocationCustomLocationAuthentication")]
        internal sealed class _Proxy : DeputyBase, azurerm.ExtendedLocationCustomLocation.IExtendedLocationCustomLocationAuthentication
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The value of authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#value ExtendedLocationCustomLocation#value}
            /// </remarks>
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
            public string Value
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#type ExtendedLocationCustomLocation#type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Type
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
