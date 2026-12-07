using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeRateCard
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeRateCard.MetronomeRateCardRates")]
    public class MetronomeRateCardRates : stripe.MetronomeRateCard.IMetronomeRateCardRates
    {
        private object _entitled;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#entitled MetronomeRateCard#entitled}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "entitled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public object Entitled
        {
            get => _entitled;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _entitled = value;
            }
        }

        /// <summary>Minor units for FLAT; fractional percentage for PERCENTAGE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#price MetronomeRateCard#price}
        /// </remarks>
        [JsiiProperty(name: "price", typeJson: "{\"primitive\":\"number\"}")]
        public double Price
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#product_id MetronomeRateCard#product_id}.</summary>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        public string ProductId
        {
            get;
            set;
        }

        /// <summary>FLAT or PERCENTAGE. FLAT with billing_frequency prices a SUBSCRIPTION product.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#rate_type MetronomeRateCard#rate_type}
        /// </remarks>
        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}")]
        public string RateType
        {
            get;
            set;
        }

        /// <summary>Inclusive ISO 8601 effective timestamp.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#starting_at MetronomeRateCard#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        public string StartingAt
        {
            get;
            set;
        }

        /// <summary>Required for a FLAT rate on a SUBSCRIPTION product (e.g. MONTHLY).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#billing_frequency MetronomeRateCard#billing_frequency}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "billingFrequency", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BillingFrequency
        {
            get;
            set;
        }

        /// <summary>Defaults to the rate card's credit type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#credit_type_id MetronomeRateCard#credit_type_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CreditTypeId
        {
            get;
            set;
        }
    }
}
