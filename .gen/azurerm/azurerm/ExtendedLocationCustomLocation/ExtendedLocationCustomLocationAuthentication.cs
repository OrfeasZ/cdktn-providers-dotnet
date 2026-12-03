using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ExtendedLocationCustomLocation
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.extendedLocationCustomLocation.ExtendedLocationCustomLocationAuthentication")]
    public class ExtendedLocationCustomLocationAuthentication : azurerm.ExtendedLocationCustomLocation.IExtendedLocationCustomLocationAuthentication
    {
        /// <summary>The value of authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#value ExtendedLocationCustomLocation#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        public string Value
        {
            get;
            set;
        }

        /// <summary>The type of authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/extended_location_custom_location#type ExtendedLocationCustomLocation#type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Type
        {
            get;
            set;
        }
    }
}
