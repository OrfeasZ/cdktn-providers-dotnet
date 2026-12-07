using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageCommitsAccessScheduleScheduleItems), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItems")]
    public interface IMetronomePackagePackageCommitsAccessScheduleScheduleItems
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#amount MetronomePackage#amount}.</summary>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        double Amount
        {
            get;
        }

        /// <summary>Offset relative to the start of this segment indicating when it should end.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration Duration
        {
            get;
        }

        /// <summary>Date relative to the contract start date indicating the start of this schedule segment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset StartingAtOffset
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageCommitsAccessScheduleScheduleItems), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItems")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItems
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#amount MetronomePackage#amount}.</summary>
            [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
            public double Amount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Offset relative to the start of this segment indicating when it should end.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#duration MetronomePackage#duration}
            /// </remarks>
            [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration Duration
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsDuration>()!;
            }

            /// <summary>Date relative to the contract start date indicating the start of this schedule segment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at_offset MetronomePackage#starting_at_offset}
            /// </remarks>
            [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset StartingAtOffset
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItemsStartingAtOffset>()!;
            }
        }
    }
}
