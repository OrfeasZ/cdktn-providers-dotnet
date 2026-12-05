using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.ZeroTrustRiskBehavior
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "cloudflare.zeroTrustRiskBehavior.ZeroTrustRiskBehaviorBehaviors")]
    public class ZeroTrustRiskBehaviorBehaviors : cloudflare.ZeroTrustRiskBehavior.IZeroTrustRiskBehaviorBehaviors
    {
        private object _enabled;

        /// <summary>Whether the behavior counts toward the risk score.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#enabled ZeroTrustRiskBehavior#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public object Enabled
        {
            get => _enabled;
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
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _enabled = value;
            }
        }

        /// <summary>Risk score points of the behavior. A null value is the same as an omitted value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#points ZeroTrustRiskBehavior#points}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "points", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Points
        {
            get;
            set;
        }

        /// <summary>Risk level of a behavior or an event. Available values: "info", "low", "medium", "high".</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#risk_level ZeroTrustRiskBehavior#risk_level}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "riskLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RiskLevel
        {
            get;
            set;
        }
    }
}
