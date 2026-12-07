using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig
    {
        /// <summary>If left blank, will default to INVOICE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_type MetronomePackage#payment_type}
        /// </remarks>
        [JsiiProperty(name: "paymentType", typeJson: "{\"primitive\":\"string\"}")]
        string PaymentType
        {
            get;
        }

        /// <summary>Metadata to be added to the Stripe invoice. Only applicable if using INVOICE as your payment type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_metadata MetronomePackage#invoice_metadata}
        /// </remarks>
        [JsiiProperty(name: "invoiceMetadata", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? InvoiceMetadata
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>If left blank, will default to INVOICE.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_type MetronomePackage#payment_type}
            /// </remarks>
            [JsiiProperty(name: "paymentType", typeJson: "{\"primitive\":\"string\"}")]
            public string PaymentType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Metadata to be added to the Stripe invoice. Only applicable if using INVOICE as your payment type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_metadata MetronomePackage#invoice_metadata}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "invoiceMetadata", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? InvoiceMetadata
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }
        }
    }
}
