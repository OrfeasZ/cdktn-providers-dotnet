using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigStripeConfig
    {
        /// <summary>If left blank, will default to INVOICE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_type MetronomePackage#payment_type}
        /// </remarks>
        [JsiiProperty(name: "paymentType", typeJson: "{\"primitive\":\"string\"}")]
        public string PaymentType
        {
            get;
            set;
        }

        /// <summary>Metadata to be added to the Stripe invoice. Only applicable if using INVOICE as your payment type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_metadata MetronomePackage#invoice_metadata}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "invoiceMetadata", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? InvoiceMetadata
        {
            get;
            set;
        }
    }
}
