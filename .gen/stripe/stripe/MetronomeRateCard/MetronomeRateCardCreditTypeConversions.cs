using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeRateCard
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeRateCard.MetronomeRateCardCreditTypeConversions")]
    public class MetronomeRateCardCreditTypeConversions : stripe.MetronomeRateCard.IMetronomeRateCardCreditTypeConversions
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#custom_credit_type_id MetronomeRateCard#custom_credit_type_id}.</summary>
        [JsiiProperty(name: "customCreditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        public string CustomCreditTypeId
        {
            get;
            set;
        }

        /// <summary>Positive finite fiat minor units per custom credit, e.g. 2 USD cents per AI credit.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_rate_card#fiat_per_custom_credit MetronomeRateCard#fiat_per_custom_credit}
        /// </remarks>
        [JsiiProperty(name: "fiatPerCustomCredit", typeJson: "{\"primitive\":\"number\"}")]
        public double FiatPerCustomCredit
        {
            get;
            set;
        }
    }
}
