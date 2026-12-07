using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCommit
{
    [JsiiInterface(nativeType: typeof(IMetronomeCustomerCommitAccessScheduleScheduleItems), fullyQualifiedName: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems")]
    public interface IMetronomeCustomerCommitAccessScheduleScheduleItems
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#amount MetronomeCustomerCommit#amount}.</summary>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        double Amount
        {
            get;
        }

        /// <summary>RFC 3339 exclusive end.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#ending_before MetronomeCustomerCommit#ending_before}
        /// </remarks>
        [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}")]
        string EndingBefore
        {
            get;
        }

        /// <summary>RFC 3339 inclusive start.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#starting_at MetronomeCustomerCommit#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        string StartingAt
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeCustomerCommitAccessScheduleScheduleItems), fullyQualifiedName: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#amount MetronomeCustomerCommit#amount}.</summary>
            [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
            public double Amount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>RFC 3339 exclusive end.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#ending_before MetronomeCustomerCommit#ending_before}
            /// </remarks>
            [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}")]
            public string EndingBefore
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>RFC 3339 inclusive start.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#starting_at MetronomeCustomerCommit#starting_at}
            /// </remarks>
            [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
            public string StartingAt
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
