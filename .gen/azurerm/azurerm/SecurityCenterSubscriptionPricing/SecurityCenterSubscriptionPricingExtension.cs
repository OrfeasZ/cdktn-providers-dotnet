using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SecurityCenterSubscriptionPricing
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.securityCenterSubscriptionPricing.SecurityCenterSubscriptionPricingExtension")]
    public class SecurityCenterSubscriptionPricingExtension : azurerm.SecurityCenterSubscriptionPricing.ISecurityCenterSubscriptionPricingExtension
    {
        /// <summary>The name of extension.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#name SecurityCenterSubscriptionPricing#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>Key/Value pairs that are required for some extensions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#additional_extension_properties SecurityCenterSubscriptionPricing#additional_extension_properties}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "additionalExtensionProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? AdditionalExtensionProperties
        {
            get;
            set;
        }
    }
}
