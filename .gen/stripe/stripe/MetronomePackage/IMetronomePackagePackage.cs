using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackage), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackage")]
    public interface IMetronomePackagePackage
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Reference this alias when creating a contract.</summary>
        /// <remarks>
        /// If the same alias is assigned to multiple packages, it will reference the package to which it was most recently assigned. It is not exposed to end customers.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#aliases MetronomePackage#aliases}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageAliases" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "aliases", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageAliases\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Aliases
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_provider MetronomePackage#billing_provider}.</summary>
        [JsiiProperty(name: "billingProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BillingProvider
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commits MetronomePackage#commits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommits" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "commits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Commits
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#contract_name MetronomePackage#contract_name}.</summary>
        [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ContractName
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credits MetronomePackage#credits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCredits" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "credits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Credits
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#delivery_method MetronomePackage#delivery_method}.</summary>
        [JsiiProperty(name: "deliveryMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DeliveryMethod
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}.</summary>
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageDuration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageDuration? Duration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Defaults to LOWEST_MULTIPLIER, which applies the greatest discount to list prices automatically.</summary>
        /// <remarks>
        /// EXPLICIT prioritization requires specifying priorities for each multiplier; the one with the lowest priority value will be prioritized first. If tiered overrides are used, prioritization must be explicit.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#multiplier_override_prioritization MetronomePackage#multiplier_override_prioritization}
        /// </remarks>
        [JsiiProperty(name: "multiplierOverridePrioritization", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MultiplierOverridePrioritization
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#net_payment_terms_days MetronomePackage#net_payment_terms_days}.</summary>
        [JsiiProperty(name: "netPaymentTermsDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NetPaymentTermsDays
        {
            get
            {
                return null;
            }
        }

        /// <summary>(contains an opaque API field).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#overrides MetronomePackage#overrides}
        /// </remarks>
        [JsiiProperty(name: "overrides", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, object>? Overrides
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#prepaid_balance_threshold_configuration MetronomePackage#prepaid_balance_threshold_configuration}.</summary>
        [JsiiProperty(name: "prepaidBalanceThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration? PrepaidBalanceThresholdConfiguration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Selects the rate card linked to the specified alias as of the contract's start date.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_alias MetronomePackage#rate_card_alias}
        /// </remarks>
        [JsiiProperty(name: "rateCardAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateCardAlias
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_id MetronomePackage#rate_card_id}.</summary>
        [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateCardId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_commits MetronomePackage#recurring_commits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "recurringCommits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? RecurringCommits
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_credits MetronomePackage#recurring_credits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "recurringCredits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? RecurringCredits
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges MetronomePackage#scheduled_charges}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageScheduledCharges" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduledCharges", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledCharges\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ScheduledCharges
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges_on_usage_invoices MetronomePackage#scheduled_charges_on_usage_invoices}.</summary>
        [JsiiProperty(name: "scheduledChargesOnUsageInvoices", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ScheduledChargesOnUsageInvoices
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_threshold_configuration MetronomePackage#spend_threshold_configuration}.</summary>
        [JsiiProperty(name: "spendThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration? SpendThresholdConfiguration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_trackers MetronomePackage#spend_trackers}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "spendTrackers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SpendTrackers
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscriptions MetronomePackage#subscriptions}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptions" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "subscriptions", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptions\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Subscriptions
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#uniqueness_key MetronomePackage#uniqueness_key}.</summary>
        [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UniquenessKey
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#usage_statement_schedule MetronomePackage#usage_statement_schedule}.</summary>
        [JsiiProperty(name: "usageStatementSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule? UsageStatementSchedule
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackage), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackage")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackage
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Reference this alias when creating a contract.</summary>
            /// <remarks>
            /// If the same alias is assigned to multiple packages, it will reference the package to which it was most recently assigned. It is not exposed to end customers.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#aliases MetronomePackage#aliases}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageAliases" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "aliases", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageAliases\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Aliases
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_provider MetronomePackage#billing_provider}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "billingProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BillingProvider
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commits MetronomePackage#commits}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommits" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "commits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Commits
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#contract_name MetronomePackage#contract_name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ContractName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credits MetronomePackage#credits}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCredits" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "credits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Credits
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#delivery_method MetronomePackage#delivery_method}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "deliveryMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DeliveryMethod
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageDuration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageDuration? Duration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageDuration?>();
            }

            /// <summary>Defaults to LOWEST_MULTIPLIER, which applies the greatest discount to list prices automatically.</summary>
            /// <remarks>
            /// EXPLICIT prioritization requires specifying priorities for each multiplier; the one with the lowest priority value will be prioritized first. If tiered overrides are used, prioritization must be explicit.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#multiplier_override_prioritization MetronomePackage#multiplier_override_prioritization}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "multiplierOverridePrioritization", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MultiplierOverridePrioritization
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#net_payment_terms_days MetronomePackage#net_payment_terms_days}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "netPaymentTermsDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NetPaymentTermsDays
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>(contains an opaque API field).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#overrides MetronomePackage#overrides}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "overrides", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, object>? Overrides
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#prepaid_balance_threshold_configuration MetronomePackage#prepaid_balance_threshold_configuration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "prepaidBalanceThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration? PrepaidBalanceThresholdConfiguration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration?>();
            }

            /// <summary>Selects the rate card linked to the specified alias as of the contract's start date.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_alias MetronomePackage#rate_card_alias}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rateCardAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateCardAlias
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_id MetronomePackage#rate_card_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateCardId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_commits MetronomePackage#recurring_commits}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "recurringCommits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? RecurringCommits
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_credits MetronomePackage#recurring_credits}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "recurringCredits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? RecurringCredits
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges MetronomePackage#scheduled_charges}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageScheduledCharges" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scheduledCharges", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledCharges\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? ScheduledCharges
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges_on_usage_invoices MetronomePackage#scheduled_charges_on_usage_invoices}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "scheduledChargesOnUsageInvoices", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ScheduledChargesOnUsageInvoices
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_threshold_configuration MetronomePackage#spend_threshold_configuration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "spendThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration? SpendThresholdConfiguration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_trackers MetronomePackage#spend_trackers}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "spendTrackers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? SpendTrackers
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscriptions MetronomePackage#subscriptions}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptions" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subscriptions", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptions\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Subscriptions
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#uniqueness_key MetronomePackage#uniqueness_key}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UniquenessKey
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#usage_statement_schedule MetronomePackage#usage_statement_schedule}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "usageStatementSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule? UsageStatementSchedule
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule?>();
            }
        }
    }
}
