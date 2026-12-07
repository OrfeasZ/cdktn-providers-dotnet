using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit\"}")]
        stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit Commit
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
        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig\"}")]
        stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig PaymentGateConfig
        {
            get;
        }

        /// <summary>Specify the amount the balance should be recharged to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recharge_to_amount MetronomePackage#recharge_to_amount}
        /// </remarks>
        [JsiiProperty(name: "rechargeToAmount", typeJson: "{\"primitive\":\"number\"}")]
        double RechargeToAmount
        {
            get;
        }

        /// <summary>Specify the threshold amount for the contract.</summary>
        /// <remarks>
        /// Each time the contract's prepaid balance lowers to this amount, a threshold charge will be initiated.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_amount MetronomePackage#threshold_amount}
        /// </remarks>
        [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
        double ThresholdAmount
        {
            get;
        }

        /// <summary>If provided, the threshold, recharge-to amount, and the resulting threshold commit amount will be in terms of this credit type instead of the fiat currency.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_credit_type_id MetronomePackage#custom_credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "customCreditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CustomCreditTypeId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration? DiscountConfiguration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Determines which balances are excluded from remaining balance calculation for threshold billing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_balance_specifiers MetronomePackage#threshold_balance_specifiers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "thresholdBalanceSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ThresholdBalanceSpecifiers
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit MetronomePackage#commit}.</summary>
            [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit Commit
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit>()!;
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
            [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig PaymentGateConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig>()!;
            }

            /// <summary>Specify the amount the balance should be recharged to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recharge_to_amount MetronomePackage#recharge_to_amount}
            /// </remarks>
            [JsiiProperty(name: "rechargeToAmount", typeJson: "{\"primitive\":\"number\"}")]
            public double RechargeToAmount
            {
                get => GetInstanceProperty<double>()!;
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
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>If provided, the threshold, recharge-to amount, and the resulting threshold commit amount will be in terms of this credit type instead of the fiat currency.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_credit_type_id MetronomePackage#custom_credit_type_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "customCreditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CustomCreditTypeId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discount_configuration MetronomePackage#discount_configuration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration? DiscountConfiguration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration?>();
            }

            /// <summary>Determines which balances are excluded from remaining balance calculation for threshold billing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#threshold_balance_specifiers MetronomePackage#threshold_balance_specifiers}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "thresholdBalanceSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? ThresholdBalanceSpecifiers
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
