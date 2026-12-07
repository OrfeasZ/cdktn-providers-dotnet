using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig")]
    public interface IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig
    {
        /// <summary>Gate access to the commit balance based on successful collection of payment.</summary>
        /// <remarks>
        /// Select STRIPE for Metronome to facilitate payment via Stripe. Select EXTERNAL to facilitate payment using your own payment integration. Select NONE if you do not wish to payment gate the commit balance.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_type MetronomePackage#payment_gate_type}
        /// </remarks>
        [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
        string PaymentGateType
        {
            get;
        }

        /// <summary>Only applicable if using PRECALCULATED as your tax type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#precalculated_tax_config MetronomePackage#precalculated_tax_config}
        /// </remarks>
        [JsiiProperty(name: "precalculatedTaxConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig? PrecalculatedTaxConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>Only applicable if using STRIPE as your payment gate type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#stripe_config MetronomePackage#stripe_config}
        /// </remarks>
        [JsiiProperty(name: "stripeConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig? StripeConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>Stripe tax is only supported for Stripe payment gateway.</summary>
        /// <remarks>
        /// Select NONE if you do not wish Metronome to calculate tax on your behalf. Leaving this field blank will default to NONE.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_type MetronomePackage#tax_type}
        /// </remarks>
        [JsiiProperty(name: "taxType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TaxType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Gate access to the commit balance based on successful collection of payment.</summary>
            /// <remarks>
            /// Select STRIPE for Metronome to facilitate payment via Stripe. Select EXTERNAL to facilitate payment using your own payment integration. Select NONE if you do not wish to payment gate the commit balance.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_type MetronomePackage#payment_gate_type}
            /// </remarks>
            [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
            public string PaymentGateType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Only applicable if using PRECALCULATED as your tax type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#precalculated_tax_config MetronomePackage#precalculated_tax_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "precalculatedTaxConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig? PrecalculatedTaxConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig?>();
            }

            /// <summary>Only applicable if using STRIPE as your payment gate type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#stripe_config MetronomePackage#stripe_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "stripeConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig? StripeConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig?>();
            }

            /// <summary>Stripe tax is only supported for Stripe payment gateway.</summary>
            /// <remarks>
            /// Select NONE if you do not wish Metronome to calculate tax on your behalf. Leaving this field blank will default to NONE.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_type MetronomePackage#tax_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "taxType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TaxType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
