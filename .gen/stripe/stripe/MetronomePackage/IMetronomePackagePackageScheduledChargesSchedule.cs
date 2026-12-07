using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageScheduledChargesSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageScheduledChargesSchedule")]
    public interface IMetronomePackagePackageScheduledChargesSchedule
    {
        /// <summary>Either provide amount or provide both unit_price and quantity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#schedule_items MetronomePackage#schedule_items}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageScheduledChargesScheduleScheduleItems" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledChargesScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
        object ScheduleItems
        {
            get;
        }

        /// <summary>Defaults to USD (cents) if not passed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageScheduledChargesSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageScheduledChargesSchedule")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageScheduledChargesSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Either provide amount or provide both unit_price and quantity.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#schedule_items MetronomePackage#schedule_items}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageScheduledChargesScheduleScheduleItems" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledChargesScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
            public object ScheduleItems
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Defaults to USD (cents) if not passed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}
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
