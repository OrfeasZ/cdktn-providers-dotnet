using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptionsSubscriptionRate), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate")]
    public interface IMetronomePackagePackageSubscriptionsSubscriptionRate
    {
        /// <summary>Frequency to bill subscription with. Together with product_id, must match existing rate on the rate card.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_frequency MetronomePackage#billing_frequency}
        /// </remarks>
        [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}")]
        string BillingFrequency
        {
            get;
        }

        /// <summary>Must be subscription type product.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
        /// </remarks>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        string ProductId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptionsSubscriptionRate), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Frequency to bill subscription with. Together with product_id, must match existing rate on the rate card.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_frequency MetronomePackage#billing_frequency}
            /// </remarks>
            [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}")]
            public string BillingFrequency
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Must be subscription type product.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
            /// </remarks>
            [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
            public string ProductId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
