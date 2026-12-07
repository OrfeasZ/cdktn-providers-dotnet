using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCreditsSubscriptionConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfig")]
    public interface IMetronomePackagePackageRecurringCreditsSubscriptionConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#apply_seat_increase_config MetronomePackage#apply_seat_increase_config}.</summary>
        [JsiiProperty(name: "applySeatIncreaseConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig ApplySeatIncreaseConfig
        {
            get;
        }

        /// <summary>ID of the subscription to configure on the recurring commit/credit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_id MetronomePackage#subscription_id}
        /// </remarks>
        [JsiiProperty(name: "subscriptionId", typeJson: "{\"primitive\":\"string\"}")]
        string SubscriptionId
        {
            get;
        }

        /// <summary>Controls when a customer can access recurring commit or credit child balances when the attached subscription is payment-gated.</summary>
        /// <remarks>
        /// <c>BILLING_PERIOD_PAID</c> releases each balance after payment for its billing period. <c>INITIAL_BILLING_PERIOD_PAID_ONLY</c> releases all balances after the first payment.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_policy MetronomePackage#access_policy}
        /// </remarks>
        [JsiiProperty(name: "accessPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AccessPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#allocation MetronomePackage#allocation}.</summary>
        [JsiiProperty(name: "allocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Allocation
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCreditsSubscriptionConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#apply_seat_increase_config MetronomePackage#apply_seat_increase_config}.</summary>
            [JsiiProperty(name: "applySeatIncreaseConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig ApplySeatIncreaseConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig>()!;
            }

            /// <summary>ID of the subscription to configure on the recurring commit/credit.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_id MetronomePackage#subscription_id}
            /// </remarks>
            [JsiiProperty(name: "subscriptionId", typeJson: "{\"primitive\":\"string\"}")]
            public string SubscriptionId
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#allocation MetronomePackage#allocation}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "allocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Allocation
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
