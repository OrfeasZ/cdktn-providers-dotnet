using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnFrontdoorSecurityPolicy
{
    [JsiiInterface(nativeType: typeof(ICdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain), fullyQualifiedName: "azurerm.cdnFrontdoorSecurityPolicy.CdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain")]
    public interface ICdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain
    {
        /// <summary>The Resource ID of the **Front Door Custom Domain** or **Front Door Endpoint** that should be bound to this Front Door Security Policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_security_policy#cdn_frontdoor_domain_id CdnFrontdoorSecurityPolicy#cdn_frontdoor_domain_id}
        /// </remarks>
        [JsiiProperty(name: "cdnFrontdoorDomainId", typeJson: "{\"primitive\":\"string\"}")]
        string CdnFrontdoorDomainId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain), fullyQualifiedName: "azurerm.cdnFrontdoorSecurityPolicy.CdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain")]
        internal sealed class _Proxy : DeputyBase, azurerm.CdnFrontdoorSecurityPolicy.ICdnFrontdoorSecurityPolicySecurityPoliciesFirewallAssociationDomain
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Resource ID of the **Front Door Custom Domain** or **Front Door Endpoint** that should be bound to this Front Door Security Policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_security_policy#cdn_frontdoor_domain_id CdnFrontdoorSecurityPolicy#cdn_frontdoor_domain_id}
            /// </remarks>
            [JsiiProperty(name: "cdnFrontdoorDomainId", typeJson: "{\"primitive\":\"string\"}")]
            public string CdnFrontdoorDomainId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
