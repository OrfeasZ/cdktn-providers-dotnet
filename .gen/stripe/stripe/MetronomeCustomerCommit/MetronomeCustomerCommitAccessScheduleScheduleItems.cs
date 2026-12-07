using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCommit
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems")]
    public class MetronomeCustomerCommitAccessScheduleScheduleItems : stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#amount MetronomeCustomerCommit#amount}.</summary>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        public double Amount
        {
            get;
            set;
        }

        /// <summary>RFC 3339 exclusive end.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#ending_before MetronomeCustomerCommit#ending_before}
        /// </remarks>
        [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}")]
        public string EndingBefore
        {
            get;
            set;
        }

        /// <summary>RFC 3339 inclusive start.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#starting_at MetronomeCustomerCommit#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        public string StartingAt
        {
            get;
            set;
        }
    }
}
