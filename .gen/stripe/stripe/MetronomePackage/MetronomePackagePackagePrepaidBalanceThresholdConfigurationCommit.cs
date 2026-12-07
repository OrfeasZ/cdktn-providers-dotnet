using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit
    {
        /// <summary>The commit product that will be used to generate the line item for commit payment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
        /// </remarks>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        public string ProductId
        {
            get;
            set;
        }

        /// <summary>Which products the threshold commit applies to.</summary>
        /// <remarks>
        /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicableProductIds
        {
            get;
            set;
        }

        /// <summary>Which tags the threshold commit applies to.</summary>
        /// <remarks>
        /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicableProductTags
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Description
        {
            get;
            set;
        }

        /// <summary>The length of time the created commit will be valid, starting from the end of the invoice's service period.</summary>
        /// <remarks>
        /// If not provided, defaults to one year.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitDuration\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitDuration? Duration
        {
            get;
            set;
        }

        /// <summary>Specify the name of the line item for the threshold charge.</summary>
        /// <remarks>
        /// If left blank, it will default to the commit product name.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Name
        {
            get;
            set;
        }

        /// <summary>The priority of the commit, used to determine drawdown order.</summary>
        /// <remarks>
        /// Lower priority commits are consumed first. Defaults to 100 if not specified.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Priority
        {
            get;
            set;
        }

        /// <summary>Whether the created commits will be charged at commit rate or list rate.</summary>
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

        /// <summary>Fraction of the created commit's unused balance that will roll over. Must be between 0 and 1.</summary>
        /// <remarks>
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
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _specifiers = value;
            }
        }
    }
}
