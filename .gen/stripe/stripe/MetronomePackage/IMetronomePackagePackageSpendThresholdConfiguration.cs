using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration")]
    public interface IMetronomePackagePackageSpendThresholdConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommit\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit Commit
        {
            get;
        }

        /// <summary>When set to false, the contract will not be evaluated against the threshold_amount.</summary>
        /// <remarks>
        /// Toggling to true will result an immediate evaluation, regardless of prior state.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_enabled MetronomePackage#is_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object IsEnabled
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_config MetronomePackage#payment_gate_config}.</summary>
        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig PaymentGateConfig
        {
            get;
        }

        /// <summary>Specify the threshold amount for the contract.</summary>
        /// <remarks>
        /// Each time the contract's usage hits this amount, a threshold charge will be initiated.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_amount MetronomePackage#threshold_amount}
        /// </remarks>
        [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
        double ThresholdAmount
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration? DiscountConfiguration
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
            [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommit\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit Commit
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit>()!;
            }

            /// <summary>When set to false, the contract will not be evaluated against the threshold_amount.</summary>
            /// <remarks>
            /// Toggling to true will result an immediate evaluation, regardless of prior state.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_enabled MetronomePackage#is_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "isEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object IsEnabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_config MetronomePackage#payment_gate_config}.</summary>
            [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig PaymentGateConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig>()!;
            }

            /// <summary>Specify the threshold amount for the contract.</summary>
            /// <remarks>
            /// Each time the contract's usage hits this amount, a threshold charge will be initiated.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_amount MetronomePackage#threshold_amount}
            /// </remarks>
            [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
            public double ThresholdAmount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration? DiscountConfiguration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration?>();
            }
        }
    }
}
