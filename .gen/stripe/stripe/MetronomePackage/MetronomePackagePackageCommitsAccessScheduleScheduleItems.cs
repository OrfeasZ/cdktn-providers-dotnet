using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItems")]
    public class MetronomePackagePackageCommitsAccessScheduleScheduleItems : stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItems
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#amount MetronomePackage#amount}.</summary>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        public double Amount
        {
            get;
            set;
        }

        /// <summary>Offset relative to the start of this segment indicating when it should end.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration Duration
        {
            get;
            set;
        }

        /// <summary>Date relative to the contract start date indicating the start of this schedule segment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset StartingAtOffset
        {
            get;
            set;
        }
    }
}
