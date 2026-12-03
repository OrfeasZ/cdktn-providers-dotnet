using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.frontdoor.FrontdoorFrontendEndpoint")]
    public class FrontdoorFrontendEndpoint : azurerm.Frontdoor.IFrontdoorFrontendEndpoint
    {
        /// <summary>The host name of the `frontend_endpoint`.</summary>
        /// <remarks>
        /// To use a name.azurefd.net domain, the name value must match the Front Door name.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#host_name Frontdoor#host_name}
        /// </remarks>
        [JsiiProperty(name: "hostName", typeJson: "{\"primitive\":\"string\"}")]
        public string HostName
        {
            get;
            set;
        }

        /// <summary>The name of the `frontend_endpoint`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        private object? _sessionAffinityEnabled;

        /// <summary>Whether to allow session affinity on this host.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_enabled Frontdoor#session_affinity_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sessionAffinityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? SessionAffinityEnabled
        {
            get => _sessionAffinityEnabled;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _sessionAffinityEnabled = value;
            }
        }

        /// <summary>The TTL to use in seconds for session affinity, if applicable.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#session_affinity_ttl_seconds Frontdoor#session_affinity_ttl_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sessionAffinityTtlSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SessionAffinityTtlSeconds
        {
            get;
            set;
        }

        /// <summary>The Web Application Firewall Policy `ID` for each host.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#web_application_firewall_policy_link_id Frontdoor#web_application_firewall_policy_link_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "webApplicationFirewallPolicyLinkId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? WebApplicationFirewallPolicyLinkId
        {
            get;
            set;
        }
    }
}
