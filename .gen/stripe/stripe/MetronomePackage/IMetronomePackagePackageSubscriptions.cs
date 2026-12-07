using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptions), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptions")]
    public interface IMetronomePackagePackageSubscriptions
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#collection_schedule MetronomePackage#collection_schedule}.</summary>
        [JsiiProperty(name: "collectionSchedule", typeJson: "{\"primitive\":\"string\"}")]
        string CollectionSchedule
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration MetronomePackage#proration}.</summary>
        [JsiiProperty(name: "proration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration Proration
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_rate MetronomePackage#subscription_rate}.</summary>
        [JsiiProperty(name: "subscriptionRate", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate SubscriptionRate
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_cycle_config MetronomePackage#billing_cycle_config}.</summary>
        [JsiiProperty(name: "billingCycleConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig? BillingCycleConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_fields MetronomePackage#custom_fields}.</summary>
        [JsiiProperty(name: "customFields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? CustomFields
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}.</summary>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        /// <summary>Lifetime of the subscription from its start. If not provided, subscription inherits contract end date.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsDuration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration? Duration
        {
            get
            {
                return null;
            }
        }

        /// <summary>The initial quantity for the subscription. It must be non-negative value. Required if quantity_management_mode is QUANTITY_ONLY.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#initial_quantity MetronomePackage#initial_quantity}
        /// </remarks>
        [JsiiProperty(name: "initialQuantity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? InitialQuantity
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_config MetronomePackage#payment_gate_config}.</summary>
        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig? PaymentGateConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>Determines how the subscription's quantity is controlled.</summary>
        /// <remarks>
        /// Defaults to QUANTITY_ONLY. <strong>QUANTITY_ONLY</strong>: The subscription quantity is specified directly on the subscription. <c>initial_quantity</c> must be provided with this option. Compatible with recurring commits/credits that use POOLED allocation. <strong>SEAT_BASED</strong>: Use when you want to pass specific seat identifiers (e.g. add user_123) to increment and decrement a subscription quantity, rather than directly providing the quantity. You must use a <strong>SEAT_BASED</strong> subscription to use a linked recurring credit with an allocation per seat. <c>seat_config</c> must be provided with this option.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity_management_mode MetronomePackage#quantity_management_mode}
        /// </remarks>
        [JsiiProperty(name: "quantityManagementMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? QuantityManagementMode
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#seat_config MetronomePackage#seat_config}.</summary>
        [JsiiProperty(name: "seatConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig? SeatConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>Relative date from contract start date corresponding to the inclusive start time for the subscription.</summary>
        /// <remarks>
        /// If not provided, defaults to contract start date
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffset\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset? StartingAtOffset
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional human-readable, per-package-unique alias for this subscription template.</summary>
        /// <remarks>
        /// Lets a contract customization reference the subscription by alias instead of its template id.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_alias MetronomePackage#subscription_alias}
        /// </remarks>
        [JsiiProperty(name: "subscriptionAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SubscriptionAlias
        {
            get
            {
                return null;
            }
        }

        /// <summary>A temporary ID used to reference the subscription in recurring commit/credit subscription configs created within the same payload.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#temporary_id MetronomePackage#temporary_id}
        /// </remarks>
        [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TemporaryId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptions), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptions")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptions
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#collection_schedule MetronomePackage#collection_schedule}.</summary>
            [JsiiProperty(name: "collectionSchedule", typeJson: "{\"primitive\":\"string\"}")]
            public string CollectionSchedule
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration MetronomePackage#proration}.</summary>
            [JsiiProperty(name: "proration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration Proration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_rate MetronomePackage#subscription_rate}.</summary>
            [JsiiProperty(name: "subscriptionRate", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate SubscriptionRate
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_cycle_config MetronomePackage#billing_cycle_config}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "billingCycleConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig? BillingCycleConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_fields MetronomePackage#custom_fields}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "customFields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? CustomFields
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Lifetime of the subscription from its start. If not provided, subscription inherits contract end date.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsDuration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration? Duration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration?>();
            }

            /// <summary>The initial quantity for the subscription. It must be non-negative value. Required if quantity_management_mode is QUANTITY_ONLY.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#initial_quantity MetronomePackage#initial_quantity}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "initialQuantity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? InitialQuantity
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_gate_config MetronomePackage#payment_gate_config}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig? PaymentGateConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig?>();
            }

            /// <summary>Determines how the subscription's quantity is controlled.</summary>
            /// <remarks>
            /// Defaults to QUANTITY_ONLY. <strong>QUANTITY_ONLY</strong>: The subscription quantity is specified directly on the subscription. <c>initial_quantity</c> must be provided with this option. Compatible with recurring commits/credits that use POOLED allocation. <strong>SEAT_BASED</strong>: Use when you want to pass specific seat identifiers (e.g. add user_123) to increment and decrement a subscription quantity, rather than directly providing the quantity. You must use a <strong>SEAT_BASED</strong> subscription to use a linked recurring credit with an allocation per seat. <c>seat_config</c> must be provided with this option.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity_management_mode MetronomePackage#quantity_management_mode}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "quantityManagementMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? QuantityManagementMode
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#seat_config MetronomePackage#seat_config}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "seatConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig? SeatConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig?>();
            }

            /// <summary>Relative date from contract start date corresponding to the inclusive start time for the subscription.</summary>
            /// <remarks>
            /// If not provided, defaults to contract start date
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffset\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset? StartingAtOffset
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset?>();
            }

            /// <summary>Optional human-readable, per-package-unique alias for this subscription template.</summary>
            /// <remarks>
            /// Lets a contract customization reference the subscription by alias instead of its template id.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_alias MetronomePackage#subscription_alias}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subscriptionAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SubscriptionAlias
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A temporary ID used to reference the subscription in recurring commit/credit subscription configs created within the same payload.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#temporary_id MetronomePackage#temporary_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TemporaryId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
