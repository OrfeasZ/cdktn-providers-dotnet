using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCredit
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeCustomerCredit.MetronomeCustomerCreditAccessScheduleScheduleItems")]
    public class MetronomeCustomerCreditAccessScheduleScheduleItems : stripe.MetronomeCustomerCredit.IMetronomeCustomerCreditAccessScheduleScheduleItems
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#amount MetronomeCustomerCredit#amount}.</summary>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        public double Amount
        {
            get;
            set;
        }

        /// <summary>RFC 3339 exclusive end.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#ending_before MetronomeCustomerCredit#ending_before}
        /// </remarks>
        [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}")]
        public string EndingBefore
        {
            get;
            set;
        }

        /// <summary>RFC 3339 inclusive start.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#starting_at MetronomeCustomerCredit#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        public string StartingAt
        {
            get;
            set;
        }
    }
}
