using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FirewallPolicy
{
    [JsiiByValue(fqn: "azurerm.firewallPolicy.FirewallPolicyIntrusionDetection")]
    public class FirewallPolicyIntrusionDetection : azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetection
    {
        /// <summary>In which mode you want to run intrusion detection: `Off`, `Alert` or `Deny`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#mode FirewallPolicy#mode}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Mode
        {
            get;
            set;
        }

        /// <summary>A list of Private IP address ranges to identify traffic direction.</summary>
        /// <remarks>
        /// By default, only ranges defined by IANA RFC 1918 are considered private IP addresses.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#private_ranges FirewallPolicy#private_ranges}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? PrivateRanges
        {
            get;
            set;
        }

        private object? _signatureOverrides;

        /// <summary>signature_overrides block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#signature_overrides FirewallPolicy#signature_overrides}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionSignatureOverrides" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "signatureOverrides", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.firewallPolicy.FirewallPolicyIntrusionDetectionSignatureOverrides\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? SignatureOverrides
        {
            get => _signatureOverrides;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionSignatureOverrides[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionSignatureOverrides).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _signatureOverrides = value;
            }
        }

        private object? _trafficBypass;

        /// <summary>traffic_bypass block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall_policy#traffic_bypass FirewallPolicy#traffic_bypass}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionTrafficBypass" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "trafficBypass", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.firewallPolicy.FirewallPolicyIntrusionDetectionTrafficBypass\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? TrafficBypass
        {
            get => _trafficBypass;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionTrafficBypass[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.FirewallPolicy.IFirewallPolicyIntrusionDetectionTrafficBypass).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _trafficBypass = value;
            }
        }
    }
}
