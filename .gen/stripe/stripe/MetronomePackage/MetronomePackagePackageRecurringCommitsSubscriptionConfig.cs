using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSubscriptionConfig")]
    public class MetronomePackagePackageRecurringCommitsSubscriptionConfig : stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSubscriptionConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#apply_seat_increase_config MetronomePackage#apply_seat_increase_config}.</summary>
        [JsiiProperty(name: "applySeatIncreaseConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSubscriptionConfigApplySeatIncreaseConfig\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSubscriptionConfigApplySeatIncreaseConfig ApplySeatIncreaseConfig
        {
            get;
            set;
        }

        /// <summary>ID of the subscription to configure on the recurring commit/credit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_id MetronomePackage#subscription_id}
        /// </remarks>
        [JsiiProperty(name: "subscriptionId", typeJson: "{\"primitive\":\"string\"}")]
        public string SubscriptionId
        {
            get;
            set;
        }

        /// <summary>Controls when a customer can access recurring commit or credit child balances when the attached subscription is payment-gated.</summary>
        /// <remarks>
        /// <c>BILLING_PERIOD_PAID</c> releases each balance after payment for its billing period. <c>INITIAL_BILLING_PERIOD_PAID_ONLY</c> releases all balances after the first payment.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_policy MetronomePackage#access_policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "accessPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AccessPolicy
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#allocation MetronomePackage#allocation}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "allocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Allocation
        {
            get;
            set;
        }
    }
}
