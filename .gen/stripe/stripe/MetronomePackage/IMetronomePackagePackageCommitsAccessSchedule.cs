using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageCommitsAccessSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsAccessSchedule")]
    public interface IMetronomePackagePackageCommitsAccessSchedule
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#schedule_items MetronomePackage#schedule_items}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItems" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
        object ScheduleItems
        {
            get;
        }

        /// <summary>Determines how the balance is drawn down.</summary>
        /// <remarks>
        /// <c>SPEND</c> deducts the dollar cost of usage. <c>QUANTITY</c> deducts the number of units used. Defaults to <c>SPEND</c> if omitted.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_type MetronomePackage#access_type}
        /// </remarks>
        [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AccessType
        {
            get
            {
                return null;
            }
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageCommitsAccessSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsAccessSchedule")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#schedule_items MetronomePackage#schedule_items}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessScheduleScheduleItems" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
            public object ScheduleItems
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Determines how the balance is drawn down.</summary>
            /// <remarks>
            /// <c>SPEND</c> deducts the dollar cost of usage. <c>QUANTITY</c> deducts the number of units used. Defaults to <c>SPEND</c> if omitted.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_type MetronomePackage#access_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AccessType
            {
                get => GetInstanceProperty<string?>();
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
