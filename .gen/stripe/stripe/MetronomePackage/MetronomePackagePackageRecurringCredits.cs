using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCredits")]
    public class MetronomePackagePackageRecurringCredits : stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits
    {
        /// <summary>The amount of commit to grant.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_amount MetronomePackage#access_amount}
        /// </remarks>
        [JsiiProperty(name: "accessAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsAccessAmount\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsAccessAmount AccessAmount
        {
            get;
            set;
        }

        /// <summary>Defines the length of the access schedule for each created commit/credit.</summary>
        /// <remarks>
        /// The value represents the number of units. Unit defaults to "PERIODS", where the length of a period is determined by the recurrence_frequency.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit_duration MetronomePackage#commit_duration}
        /// </remarks>
        [JsiiProperty(name: "commitDuration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsCommitDuration\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsCommitDuration CommitDuration
        {
            get;
            set;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        public double Priority
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}.</summary>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        public string ProductId
        {
            get;
            set;
        }

        /// <summary>Offset relative to the contract start date that determines the start time for the first commit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffset\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsStartingAtOffset StartingAtOffset
        {
            get;
            set;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicableProductIds
        {
            get;
            set;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicableProductTags
        {
            get;
            set;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Description
        {
            get;
            set;
        }

        /// <summary>Offset relative to the recurring credit start that determines when the contract will stop creating recurring commits. optional.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsDuration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsDuration? Duration
        {
            get;
            set;
        }

        /// <summary>displayed on invoices. will be passed through to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Name
        {
            get;
            set;
        }

        /// <summary>Determines whether the first and last commit will be prorated.</summary>
        /// <remarks>
        /// If not provided, the default is FIRST_AND_LAST (i.e. prorate both the first and last commits).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration MetronomePackage#proration}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "proration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Proration
        {
            get;
            set;
        }

        /// <summary>Optional rounding configuration for prorated recurring credit amounts.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration_rounding MetronomePackage#proration_rounding}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "prorationRounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding? ProrationRounding
        {
            get;
            set;
        }

        /// <summary>Whether the created commits will use the commit rate or list rate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_type MetronomePackage#rate_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RateType
        {
            get;
            set;
        }

        /// <summary>The frequency at which the recurring commits will be created.</summary>
        /// <remarks>
        /// If not provided: - The commits will be created on the usage invoice frequency. If provided: - The period defined in the duration will correspond to this frequency. - Commits will be created aligned with the recurring commit's starting_at rather than the usage invoice dates. - Daily recurring commits have a limit of one per contract, and are unable to be created with seat-based subscriptions
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurrence_frequency MetronomePackage#recurrence_frequency}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recurrenceFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecurrenceFrequency
        {
            get;
            set;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// This controls how much of an individual unexpired commit will roll over upon contract transition. Must be between 0 and 1.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RolloverFraction
        {
            get;
            set;
        }

        private object? _specifiers;

        /// <summary>List of filters that determine what kind of customer usage draws down a commit or credit.</summary>
        /// <remarks>
        /// A customer's usage needs to meet the condition of at least one of the specifiers to contribute to a commit's or credit's drawdown. This field cannot be used together with <c>applicable_product_ids</c> or <c>applicable_product_tags</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#specifiers MetronomePackage#specifiers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Specifiers
        {
            get => _specifiers;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _specifiers = value;
            }
        }

        /// <summary>Attach a subscription to the recurring commit/credit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_config MetronomePackage#subscription_config}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subscriptionConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfig\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfig? SubscriptionConfig
        {
            get;
            set;
        }

        /// <summary>A temporary ID that can be used to reference the recurring commit for commit specific overrides.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#temporary_id MetronomePackage#temporary_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TemporaryId
        {
            get;
            set;
        }
    }
}
