using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfiguration : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit Commit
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
        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig PaymentGateConfig
        {
            get;
            set;
        }

        /// <summary>Specify the amount the balance should be recharged to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recharge_to_amount MetronomePackage#recharge_to_amount}
        /// </remarks>
        [JsiiProperty(name: "rechargeToAmount", typeJson: "{\"primitive\":\"number\"}")]
        public double RechargeToAmount
        {
            get;
            set;
        }

        /// <summary>Specify the threshold amount for the contract.</summary>
        /// <remarks>
        /// Each time the contract's prepaid balance lowers to this amount, a threshold charge will be initiated.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_amount MetronomePackage#threshold_amount}
        /// </remarks>
        [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
        public double ThresholdAmount
        {
            get;
            set;
        }

        /// <summary>If provided, the threshold, recharge-to amount, and the resulting threshold commit amount will be in terms of this credit type instead of the fiat currency.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_credit_type_id MetronomePackage#custom_credit_type_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customCreditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CustomCreditTypeId
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration? DiscountConfiguration
        {
            get;
            set;
        }

        private object? _thresholdBalanceSpecifiers;

        /// <summary>Determines which balances are excluded from remaining balance calculation for threshold billing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_balance_specifiers MetronomePackage#threshold_balance_specifiers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "thresholdBalanceSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? ThresholdBalanceSpecifiers
        {
            get => _thresholdBalanceSpecifiers;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _thresholdBalanceSpecifiers = value;
            }
        }
    }
}
