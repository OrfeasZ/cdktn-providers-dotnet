using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptionsPaymentGateConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig")]
    public interface IMetronomePackagePackageSubscriptionsPaymentGateConfig
    {
        /// <summary>Gate access to the subscription based on successful collection of payment.</summary>
        /// <remarks>
        /// Select STRIPE for Metronome to facilitate payment via Stripe.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_type MetronomePackage#payment_gate_type}
        /// </remarks>
        [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
        string PaymentGateType
        {
            get;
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptionsPaymentGateConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Gate access to the subscription based on successful collection of payment.</summary>
            /// <remarks>
            /// Select STRIPE for Metronome to facilitate payment via Stripe.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_type MetronomePackage#payment_gate_type}
            /// </remarks>
            [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
            public string PaymentGateType
            {
                get => GetInstanceProperty<string>()!;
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
