using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    [JsiiInterface(nativeType: typeof(IFrontdoorFrontendEndpoint), fullyQualifiedName: "azurerm.frontdoor.FrontdoorFrontendEndpoint")]
    public interface IFrontdoorFrontendEndpoint
    {
        /// <summary>The host name of the `frontend_endpoint`.</summary>
        /// <remarks>
        /// To use a name.azurefd.net domain, the name value must match the Front Door name.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#host_name Frontdoor#host_name}
        /// </remarks>
        [JsiiProperty(name: "hostName", typeJson: "{\"primitive\":\"string\"}")]
        string HostName
        {
            get;
        }

        /// <summary>The name of the `frontend_endpoint`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Whether to allow session affinity on this host.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_enabled Frontdoor#session_affinity_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "sessionAffinityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SessionAffinityEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The TTL to use in seconds for session affinity, if applicable.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_ttl_seconds Frontdoor#session_affinity_ttl_seconds}
        /// </remarks>
        [JsiiProperty(name: "sessionAffinityTtlSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SessionAffinityTtlSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Web Application Firewall Policy `ID` for each host.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#web_application_firewall_policy_link_id Frontdoor#web_application_firewall_policy_link_id}
        /// </remarks>
        [JsiiProperty(name: "webApplicationFirewallPolicyLinkId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? WebApplicationFirewallPolicyLinkId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorFrontendEndpoint), fullyQualifiedName: "azurerm.frontdoor.FrontdoorFrontendEndpoint")]
        internal sealed class _Proxy : DeputyBase, azurerm.Frontdoor.IFrontdoorFrontendEndpoint
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The host name of the `frontend_endpoint`.</summary>
            /// <remarks>
            /// To use a name.azurefd.net domain, the name value must match the Front Door name.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#host_name Frontdoor#host_name}
            /// </remarks>
            [JsiiProperty(name: "hostName", typeJson: "{\"primitive\":\"string\"}")]
            public string HostName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the `frontend_endpoint`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether to allow session affinity on this host.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_enabled Frontdoor#session_affinity_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sessionAffinityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SessionAffinityEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The TTL to use in seconds for session affinity, if applicable.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_ttl_seconds Frontdoor#session_affinity_ttl_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sessionAffinityTtlSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SessionAffinityTtlSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The Web Application Firewall Policy `ID` for each host.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#web_application_firewall_policy_link_id Frontdoor#web_application_firewall_policy_link_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "webApplicationFirewallPolicyLinkId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? WebApplicationFirewallPolicyLinkId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
