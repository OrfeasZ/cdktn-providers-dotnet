using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeRateCard
{
    [JsiiInterface(nativeType: typeof(IMetronomeRateCardRates), fullyQualifiedName: "stripe.metronomeRateCard.MetronomeRateCardRates")]
    public interface IMetronomeRateCardRates
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#entitled MetronomeRateCard#entitled}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "entitled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Entitled
        {
            get;
        }

        /// <summary>Minor units for FLAT; fractional percentage for PERCENTAGE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#price MetronomeRateCard#price}
        /// </remarks>
        [JsiiProperty(name: "price", typeJson: "{\"primitive\":\"number\"}")]
        double Price
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#product_id MetronomeRateCard#product_id}.</summary>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        string ProductId
        {
            get;
        }

        /// <summary>FLAT or PERCENTAGE. FLAT with billing_frequency prices a SUBSCRIPTION product.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#rate_type MetronomeRateCard#rate_type}
        /// </remarks>
        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}")]
        string RateType
        {
            get;
        }

        /// <summary>Inclusive ISO 8601 effective timestamp.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#starting_at MetronomeRateCard#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        string StartingAt
        {
            get;
        }

        /// <summary>Required for a FLAT rate on a SUBSCRIPTION product (e.g. MONTHLY).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#billing_frequency MetronomeRateCard#billing_frequency}
        /// </remarks>
        [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BillingFrequency
        {
            get
            {
                return null;
            }
        }

        /// <summary>Defaults to the rate card's credit type.</summary>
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomeRateCardRates), fullyQualifiedName: "stripe.metronomeRateCard.MetronomeRateCardRates")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeRateCard.IMetronomeRateCardRates
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#entitled MetronomeRateCard#entitled}.</summary>
            /// <remarks>
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "entitled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Entitled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Minor units for FLAT; fractional percentage for PERCENTAGE.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#price MetronomeRateCard#price}
            /// </remarks>
            [JsiiProperty(name: "price", typeJson: "{\"primitive\":\"number\"}")]
            public double Price
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#product_id MetronomeRateCard#product_id}.</summary>
            [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
            public string ProductId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>FLAT or PERCENTAGE. FLAT with billing_frequency prices a SUBSCRIPTION product.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#rate_type MetronomeRateCard#rate_type}
            /// </remarks>
            [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}")]
            public string RateType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Inclusive ISO 8601 effective timestamp.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#starting_at MetronomeRateCard#starting_at}
            /// </remarks>
            [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
            public string StartingAt
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Required for a FLAT rate on a SUBSCRIPTION product (e.g. MONTHLY).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#billing_frequency MetronomeRateCard#billing_frequency}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BillingFrequency
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Defaults to the rate card's credit type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_id MetronomeRateCard#credit_type_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CreditTypeId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
