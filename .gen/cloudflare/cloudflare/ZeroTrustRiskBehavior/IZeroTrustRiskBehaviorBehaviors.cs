using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.ZeroTrustRiskBehavior
{
    [JsiiInterface(nativeType: typeof(IZeroTrustRiskBehaviorBehaviors), fullyQualifiedName: "cloudflare.zeroTrustRiskBehavior.ZeroTrustRiskBehaviorBehaviors")]
    public interface IZeroTrustRiskBehaviorBehaviors
    {
        /// <summary>Whether the behavior counts toward the risk score.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#enabled ZeroTrustRiskBehavior#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        /// <summary>Risk score points of the behavior. A null value is the same as an omitted value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#points ZeroTrustRiskBehavior#points}
        /// </remarks>
        [JsiiProperty(name: "points", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Points
        {
            get
            {
                return null;
            }
        }

        /// <summary>Risk level of a behavior or an event. Available values: "info", "low", "medium", "high".</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#risk_level ZeroTrustRiskBehavior#risk_level}
        /// </remarks>
        [JsiiProperty(name: "riskLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RiskLevel
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IZeroTrustRiskBehaviorBehaviors), fullyQualifiedName: "cloudflare.zeroTrustRiskBehavior.ZeroTrustRiskBehaviorBehaviors")]
        internal sealed class _Proxy : DeputyBase, cloudflare.ZeroTrustRiskBehavior.IZeroTrustRiskBehaviorBehaviors
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether the behavior counts toward the risk score.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#enabled ZeroTrustRiskBehavior#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Risk score points of the behavior. A null value is the same as an omitted value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#points ZeroTrustRiskBehavior#points}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "points", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Points
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Risk level of a behavior or an event. Available values: "info", "low", "medium", "high".</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_risk_behavior#risk_level ZeroTrustRiskBehavior#risk_level}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "riskLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RiskLevel
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
