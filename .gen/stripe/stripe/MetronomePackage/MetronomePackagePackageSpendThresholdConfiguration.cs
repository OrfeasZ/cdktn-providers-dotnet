using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration")]
    public class MetronomePackagePackageSpendThresholdConfiguration : stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommit\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit Commit
        {
            get;
            set;
        }

        private object _isEnabled;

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
            get => _isEnabled;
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
                _isEnabled = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_config MetronomePackage#payment_gate_config}.</summary>
        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig PaymentGateConfig
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration? DiscountConfiguration
        {
            get;
            set;
        }
    }
}
