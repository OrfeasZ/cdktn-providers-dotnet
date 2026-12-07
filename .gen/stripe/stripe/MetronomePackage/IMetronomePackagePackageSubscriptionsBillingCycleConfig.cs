using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptionsBillingCycleConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig")]
    public interface IMetronomePackagePackageSubscriptionsBillingCycleConfig
    {
        /// <summary>Controls whether subscriptions consolidate onto usage invoices. Defaults to ON_USAGE_INVOICE if omitted.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_placement MetronomePackage#invoice_placement}
        /// </remarks>
        [JsiiProperty(name: "invoicePlacement", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? InvoicePlacement
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptionsBillingCycleConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Controls whether subscriptions consolidate onto usage invoices. Defaults to ON_USAGE_INVOICE if omitted.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_placement MetronomePackage#invoice_placement}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "invoicePlacement", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? InvoicePlacement
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
