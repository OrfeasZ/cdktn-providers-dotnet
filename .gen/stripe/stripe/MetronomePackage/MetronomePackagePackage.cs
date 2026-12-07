using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackage")]
    public class MetronomePackagePackage : stripe.MetronomePackage.IMetronomePackagePackage
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        private object? _aliases;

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
            get => _aliases;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageAliases[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageAliases).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _aliases = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#billing_provider MetronomePackage#billing_provider}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "billingProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BillingProvider
        {
            get;
            set;
        }

        private object? _commits;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#commits MetronomePackage#commits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommits" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "commits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Commits
        {
            get => _commits;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageCommits[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageCommits).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _commits = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#contract_name MetronomePackage#contract_name}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ContractName
        {
            get;
            set;
        }

        private object? _credits;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credits MetronomePackage#credits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCredits" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "credits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Credits
        {
            get => _credits;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageCredits[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageCredits).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _credits = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#delivery_method MetronomePackage#delivery_method}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "deliveryMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DeliveryMethod
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageDuration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageDuration? Duration
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#net_payment_terms_days MetronomePackage#net_payment_terms_days}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "netPaymentTermsDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NetPaymentTermsDays
        {
            get;
            set;
        }

        /// <summary>(contains an opaque API field).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#overrides MetronomePackage#overrides}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "overrides", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, object>? Overrides
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#prepaid_balance_threshold_configuration MetronomePackage#prepaid_balance_threshold_configuration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "prepaidBalanceThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration? PrepaidBalanceThresholdConfiguration
        {
            get;
            set;
        }

        /// <summary>Selects the rate card linked to the specified alias as of the contract's start date.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_alias MetronomePackage#rate_card_alias}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "rateCardAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RateCardAlias
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_id MetronomePackage#rate_card_id}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RateCardId
        {
            get;
            set;
        }

        private object? _recurringCommits;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_commits MetronomePackage#recurring_commits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recurringCommits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? RecurringCommits
        {
            get => _recurringCommits;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommits).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _recurringCommits = value;
            }
        }

        private object? _recurringCredits;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_credits MetronomePackage#recurring_credits}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recurringCredits", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCredits\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? RecurringCredits
        {
            get => _recurringCredits;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _recurringCredits = value;
            }
        }

        private object? _scheduledCharges;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges MetronomePackage#scheduled_charges}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageScheduledCharges" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scheduledCharges", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledCharges\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? ScheduledCharges
        {
            get => _scheduledCharges;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageScheduledCharges[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageScheduledCharges).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _scheduledCharges = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#scheduled_charges_on_usage_invoices MetronomePackage#scheduled_charges_on_usage_invoices}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "scheduledChargesOnUsageInvoices", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ScheduledChargesOnUsageInvoices
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_threshold_configuration MetronomePackage#spend_threshold_configuration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "spendThresholdConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration? SpendThresholdConfiguration
        {
            get;
            set;
        }

        private object? _spendTrackers;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_trackers MetronomePackage#spend_trackers}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "spendTrackers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? SpendTrackers
        {
            get => _spendTrackers;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _spendTrackers = value;
            }
        }

        private object? _subscriptions;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#subscriptions MetronomePackage#subscriptions}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptions" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subscriptions", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptions\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Subscriptions
        {
            get => _subscriptions;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageSubscriptions[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptions).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _subscriptions = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#uniqueness_key MetronomePackage#uniqueness_key}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UniquenessKey
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#usage_statement_schedule MetronomePackage#usage_statement_schedule}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "usageStatementSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule? UsageStatementSchedule
        {
            get;
            set;
        }
    }
}
