using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig")]
    public class MetronomePackagePackageSubscriptionsBillingCycleConfig : stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig
    {
        /// <summary>Controls whether subscriptions consolidate onto usage invoices. Defaults to ON_USAGE_INVOICE if omitted.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_placement MetronomePackage#invoice_placement}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "invoicePlacement", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? InvoicePlacement
        {
            get;
            set;
        }
    }
}
