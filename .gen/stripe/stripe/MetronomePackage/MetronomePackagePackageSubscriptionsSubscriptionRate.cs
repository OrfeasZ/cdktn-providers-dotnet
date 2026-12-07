using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate")]
    public class MetronomePackagePackageSubscriptionsSubscriptionRate : stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate
    {
        /// <summary>Frequency to bill subscription with. Together with product_id, must match existing rate on the rate card.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_frequency MetronomePackage#billing_frequency}
        /// </remarks>
        [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}")]
        public string BillingFrequency
        {
            get;
            set;
        }

        /// <summary>Must be subscription type product.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
        /// </remarks>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        public string ProductId
        {
            get;
            set;
        }
    }
}
