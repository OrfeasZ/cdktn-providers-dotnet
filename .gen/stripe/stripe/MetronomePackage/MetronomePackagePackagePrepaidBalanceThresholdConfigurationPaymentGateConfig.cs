using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig
    {
        /// <summary>Gate access to the commit balance based on successful collection of payment.</summary>
        /// <remarks>
        /// Select STRIPE for Metronome to facilitate payment via Stripe. Select EXTERNAL to facilitate payment using your own payment integration. Select NONE if you do not wish to payment gate the commit balance.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_type MetronomePackage#payment_gate_type}
        /// </remarks>
        [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
        public string PaymentGateType
        {
            get;
            set;
        }

        /// <summary>Only applicable if using PRECALCULATED as your tax type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#precalculated_tax_config MetronomePackage#precalculated_tax_config}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "precalculatedTaxConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig? PrecalculatedTaxConfig
        {
            get;
            set;
        }

        /// <summary>Only applicable if using STRIPE as your payment gate type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#stripe_config MetronomePackage#stripe_config}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "stripeConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig? StripeConfig
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
