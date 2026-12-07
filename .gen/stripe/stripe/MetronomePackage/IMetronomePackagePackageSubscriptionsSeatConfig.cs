using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptionsSeatConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig")]
    public interface IMetronomePackagePackageSubscriptionsSeatConfig
    {
        /// <summary>The property name, sent on usage events, that identifies the seat ID associated with the usage event.</summary>
        /// <remarks>
        /// For example, the property name might be seat_id or user_id. The property must be set as a group key on billable metrics and a presentation/pricing group key on contract products. This allows linked recurring credits with an allocation per seat to be consumed by only one seat's usage.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#seat_group_key MetronomePackage#seat_group_key}
        /// </remarks>
        [JsiiProperty(name: "seatGroupKey", typeJson: "{\"primitive\":\"string\"}")]
        string SeatGroupKey
        {
            get;
        }

        /// <summary>The initial amount of unassigned seats on this subscription.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#initial_unassigned_seats MetronomePackage#initial_unassigned_seats}
        /// </remarks>
        [JsiiProperty(name: "initialUnassignedSeats", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? InitialUnassignedSeats
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptionsSeatConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The property name, sent on usage events, that identifies the seat ID associated with the usage event.</summary>
            /// <remarks>
            /// For example, the property name might be seat_id or user_id. The property must be set as a group key on billable metrics and a presentation/pricing group key on contract products. This allows linked recurring credits with an allocation per seat to be consumed by only one seat's usage.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#seat_group_key MetronomePackage#seat_group_key}
            /// </remarks>
            [JsiiProperty(name: "seatGroupKey", typeJson: "{\"primitive\":\"string\"}")]
            public string SeatGroupKey
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The initial amount of unassigned seats on this subscription.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#initial_unassigned_seats MetronomePackage#initial_unassigned_seats}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "initialUnassignedSeats", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? InitialUnassignedSeats
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
