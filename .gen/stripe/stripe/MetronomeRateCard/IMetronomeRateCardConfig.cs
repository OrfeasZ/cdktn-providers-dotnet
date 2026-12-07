using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeRateCard
{
    [JsiiInterface(nativeType: typeof(IMetronomeRateCardConfig), fullyQualifiedName: "stripe.metronomeRateCard.MetronomeRateCardConfig")]
    public interface IMetronomeRateCardConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#name MetronomeRateCard#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Custom pricing-unit conversions into fiat minor units.</summary>
        /// <remarks>
        /// Changing this immutable conversion list replaces the card. Omitted conversions are unmanaged; explicit lists track only their listed credit types.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_conversions MetronomeRateCard#credit_type_conversions}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeRateCard.IMetronomeRateCardCreditTypeConversions" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "creditTypeConversions", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeRateCard.MetronomeRateCardCreditTypeConversions\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? CreditTypeConversions
        {
            get
            {
                return null;
            }
        }

        /// <summary>Metronome credit type ID. Omit to use the account's default USD (cents) credit type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_id MetronomeRateCard#credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CreditTypeId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#description MetronomeRateCard#description}.</summary>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        /// <summary>Minor units per metric unit for a single rate. Required with usage_product_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#price_cents MetronomeRateCard#price_cents}
        /// </remarks>
        [JsiiProperty(name: "priceCents", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? PriceCents
        {
            get
            {
                return null;
            }
        }

        /// <summary>Explicit rates to add when creating the card.</summary>
        /// <remarks>
        /// Each is an addRate API call. Rates cannot be deleted individually; replacing the card archives it.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#rates MetronomeRateCard#rates}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeRateCard.IMetronomeRateCardRates" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "rates", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeRateCard.MetronomeRateCardRates\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Rates
        {
            get
            {
                return null;
            }
        }

        /// <summary>UTC hour-boundary effective timestamp. Omit to start at the beginning of the current UTC hour when created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#starting_at MetronomeRateCard#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StartingAt
        {
            get
            {
                return null;
            }
        }

        /// <summary>Usage product for a single FLAT rate. Omit to create the card alone.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#usage_product_id MetronomeRateCard#usage_product_id}
        /// </remarks>
        [JsiiProperty(name: "usageProductId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UsageProductId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeRateCardConfig), fullyQualifiedName: "stripe.metronomeRateCard.MetronomeRateCardConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeRateCard.IMetronomeRateCardConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#name MetronomeRateCard#name}.</summary>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Custom pricing-unit conversions into fiat minor units.</summary>
            /// <remarks>
            /// Changing this immutable conversion list replaces the card. Omitted conversions are unmanaged; explicit lists track only their listed credit types.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_conversions MetronomeRateCard#credit_type_conversions}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeRateCard.IMetronomeRateCardCreditTypeConversions" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "creditTypeConversions", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeRateCard.MetronomeRateCardCreditTypeConversions\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? CreditTypeConversions
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Metronome credit type ID. Omit to use the account's default USD (cents) credit type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_id MetronomeRateCard#credit_type_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CreditTypeId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#description MetronomeRateCard#description}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Minor units per metric unit for a single rate. Required with usage_product_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#price_cents MetronomeRateCard#price_cents}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "priceCents", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? PriceCents
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Explicit rates to add when creating the card.</summary>
            /// <remarks>
            /// Each is an addRate API call. Rates cannot be deleted individually; replacing the card archives it.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#rates MetronomeRateCard#rates}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeRateCard.IMetronomeRateCardRates" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rates", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeRateCard.MetronomeRateCardRates\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Rates
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>UTC hour-boundary effective timestamp. Omit to start at the beginning of the current UTC hour when created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#starting_at MetronomeRateCard#starting_at}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StartingAt
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Usage product for a single FLAT rate. Omit to create the card alone.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#usage_product_id MetronomeRateCard#usage_product_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "usageProductId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UsageProductId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
