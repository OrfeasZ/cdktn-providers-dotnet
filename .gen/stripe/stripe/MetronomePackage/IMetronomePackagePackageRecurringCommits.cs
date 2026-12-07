using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCommits), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommits")]
    public interface IMetronomePackagePackageRecurringCommits
    {
        /// <summary>The amount of commit to grant.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_amount MetronomePackage#access_amount}
        /// </remarks>
        [JsiiProperty(name: "accessAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsAccessAmount\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsAccessAmount AccessAmount
        {
            get;
        }

        /// <summary>Defines the length of the access schedule for each created commit/credit.</summary>
        /// <remarks>
        /// The value represents the number of units. Unit defaults to "PERIODS", where the length of a period is determined by the recurrence_frequency.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit_duration MetronomePackage#commit_duration}
        /// </remarks>
        [JsiiProperty(name: "commitDuration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsCommitDuration\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsCommitDuration CommitDuration
        {
            get;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        double Priority
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}.</summary>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        string ProductId
        {
            get;
        }

        /// <summary>Offset relative to the contract start date that determines the start time for the first commit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsStartingAtOffset\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsStartingAtOffset StartingAtOffset
        {
            get;
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
        /// </remarks>
        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicableProductIds
        {
            get
            {
                return null;
            }
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
        /// </remarks>
        [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicableProductTags
        {
            get
            {
                return null;
            }
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}
        /// </remarks>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        /// <summary>Offset relative to the recurring credit start that determines when the contract will stop creating recurring commits. optional.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsDuration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsDuration? Duration
        {
            get
            {
                return null;
            }
        }

        /// <summary>The amount the customer should be billed for the commit. Not required.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_amount MetronomePackage#invoice_amount}
        /// </remarks>
        [JsiiProperty(name: "invoiceAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsInvoiceAmount\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsInvoiceAmount? InvoiceAmount
        {
            get
            {
                return null;
            }
        }

        /// <summary>displayed on invoices. will be passed through to the individual commits.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>Determines whether the first and last commit will be prorated.</summary>
        /// <remarks>
        /// If not provided, the default is FIRST_AND_LAST (i.e. prorate both the first and last commits).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration MetronomePackage#proration}
        /// </remarks>
        [JsiiProperty(name: "proration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Proration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional rounding configuration for prorated recurring commit amounts.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration_rounding MetronomePackage#proration_rounding}
        /// </remarks>
        [JsiiProperty(name: "prorationRounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding? ProrationRounding
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether the created commits will use the commit rate or list rate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_type MetronomePackage#rate_type}
        /// </remarks>
        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The frequency at which the recurring commits will be created.</summary>
        /// <remarks>
        /// If not provided: - The commits will be created on the usage invoice frequency. If provided: - The period defined in the duration will correspond to this frequency. - Commits will be created aligned with the recurring commit's starting_at rather than the usage invoice dates. - Daily recurring commits have a limit of one per contract, and are unable to be created with seat-based subscriptions
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurrence_frequency MetronomePackage#recurrence_frequency}
        /// </remarks>
        [JsiiProperty(name: "recurrenceFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RecurrenceFrequency
        {
            get
            {
                return null;
            }
        }

        /// <summary>Will be passed down to the individual commits.</summary>
        /// <remarks>
        /// This controls how much of an individual unexpired commit will roll over upon contract transition. Must be between 0 and 1.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
        /// </remarks>
        [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RolloverFraction
        {
            get
            {
                return null;
            }
        }

        /// <summary>List of filters that determine what kind of customer usage draws down a commit or credit.</summary>
        /// <remarks>
        /// A customer's usage needs to meet the condition of at least one of the specifiers to contribute to a commit's or credit's drawdown. This field cannot be used together with <c>applicable_product_ids</c> or <c>applicable_product_tags</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#specifiers MetronomePackage#specifiers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Specifiers
        {
            get
            {
                return null;
            }
        }

        /// <summary>Attach a subscription to the recurring commit/credit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_config MetronomePackage#subscription_config}
        /// </remarks>
        [JsiiProperty(name: "subscriptionConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSubscriptionConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSubscriptionConfig? SubscriptionConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>A temporary ID that can be used to reference the recurring commit for commit specific overrides.</summary>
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCommits), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommits")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The amount of commit to grant.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_amount MetronomePackage#access_amount}
            /// </remarks>
            [JsiiProperty(name: "accessAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsAccessAmount\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsAccessAmount AccessAmount
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsAccessAmount>()!;
            }

            /// <summary>Defines the length of the access schedule for each created commit/credit.</summary>
            /// <remarks>
            /// The value represents the number of units. Unit defaults to "PERIODS", where the length of a period is determined by the recurrence_frequency.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commit_duration MetronomePackage#commit_duration}
            /// </remarks>
            [JsiiProperty(name: "commitDuration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsCommitDuration\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsCommitDuration CommitDuration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsCommitDuration>()!;
            }

            /// <summary>Will be passed down to the individual commits.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
            /// </remarks>
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
            public double Priority
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}.</summary>
            [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
            public string ProductId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Offset relative to the contract start date that determines the start time for the first commit.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
            /// </remarks>
            [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsStartingAtOffset\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsStartingAtOffset StartingAtOffset
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsStartingAtOffset>()!;
            }

            /// <summary>Will be passed down to the individual commits.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicableProductIds
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Will be passed down to the individual commits.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicableProductTags
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Will be passed down to the individual commits.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Offset relative to the recurring credit start that determines when the contract will stop creating recurring commits. optional.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsDuration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsDuration? Duration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsDuration?>();
            }

            /// <summary>The amount the customer should be billed for the commit. Not required.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_amount MetronomePackage#invoice_amount}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "invoiceAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsInvoiceAmount\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsInvoiceAmount? InvoiceAmount
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsInvoiceAmount?>();
            }

            /// <summary>displayed on invoices. will be passed through to the individual commits.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Optional rounding configuration for prorated recurring commit amounts.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#proration_rounding MetronomePackage#proration_rounding}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "prorationRounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding? ProrationRounding
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding?>();
            }

            /// <summary>Whether the created commits will use the commit rate or list rate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_type MetronomePackage#rate_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateType
            {
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<double?>();
            }

            /// <summary>List of filters that determine what kind of customer usage draws down a commit or credit.</summary>
            /// <remarks>
            /// A customer's usage needs to meet the condition of at least one of the specifiers to contribute to a commit's or credit's drawdown. This field cannot be used together with <c>applicable_product_ids</c> or <c>applicable_product_tags</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#specifiers MetronomePackage#specifiers}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSpecifiers" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Specifiers
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Attach a subscription to the recurring commit/credit.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscription_config MetronomePackage#subscription_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subscriptionConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSubscriptionConfig\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSubscriptionConfig? SubscriptionConfig
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSubscriptionConfig?>();
            }

            /// <summary>A temporary ID that can be used to reference the recurring commit for commit specific overrides.</summary>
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
