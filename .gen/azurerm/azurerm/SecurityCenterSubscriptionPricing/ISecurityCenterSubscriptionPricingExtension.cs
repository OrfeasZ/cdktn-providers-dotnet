using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SecurityCenterSubscriptionPricing
{
    [JsiiInterface(nativeType: typeof(ISecurityCenterSubscriptionPricingExtension), fullyQualifiedName: "azurerm.securityCenterSubscriptionPricing.SecurityCenterSubscriptionPricingExtension")]
    public interface ISecurityCenterSubscriptionPricingExtension
    {
        /// <summary>The name of extension.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#name SecurityCenterSubscriptionPricing#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Key/Value pairs that are required for some extensions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#additional_extension_properties SecurityCenterSubscriptionPricing#additional_extension_properties}
        /// </remarks>
        [JsiiProperty(name: "additionalExtensionProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? AdditionalExtensionProperties
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISecurityCenterSubscriptionPricingExtension), fullyQualifiedName: "azurerm.securityCenterSubscriptionPricing.SecurityCenterSubscriptionPricingExtension")]
        internal sealed class _Proxy : DeputyBase, azurerm.SecurityCenterSubscriptionPricing.ISecurityCenterSubscriptionPricingExtension
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of extension.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#name SecurityCenterSubscriptionPricing#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Key/Value pairs that are required for some extensions.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_subscription_pricing#additional_extension_properties SecurityCenterSubscriptionPricing#additional_extension_properties}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "additionalExtensionProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? AdditionalExtensionProperties
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }
        }
    }
}
