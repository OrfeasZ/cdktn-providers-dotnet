using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItems")]
    public class MetronomePackagePackageCreditsAccessScheduleScheduleItems : stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItems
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
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration Duration
        {
            get;
            set;
        }

        /// <summary>Date relative to the contract start date indicating the start of this schedule segment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset StartingAtOffset
        {
            get;
            set;
        }
    }
}
