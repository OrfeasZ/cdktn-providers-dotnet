using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCommit
{
    [JsiiInterface(nativeType: typeof(IMetronomeCustomerCommitAccessSchedule), fullyQualifiedName: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessSchedule")]
    public interface IMetronomeCustomerCommitAccessSchedule
    {
        /// <summary>SPEND or QUANTITY.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#access_type MetronomeCustomerCommit#access_type}
        /// </remarks>
        [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}")]
        string AccessType
        {
            get;
        }

        /// <summary>Pricing unit ID for this balance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#credit_type_id MetronomeCustomerCommit#credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        string CreditTypeId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#schedule_items MetronomeCustomerCommit#schedule_items}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
        object ScheduleItems
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeCustomerCommitAccessSchedule), fullyQualifiedName: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessSchedule")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>SPEND or QUANTITY.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#access_type MetronomeCustomerCommit#access_type}
            /// </remarks>
            [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}")]
            public string AccessType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Pricing unit ID for this balance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#credit_type_id MetronomeCustomerCommit#credit_type_id}
            /// </remarks>
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
            public string CreditTypeId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#schedule_items MetronomeCustomerCommit#schedule_items}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
            public object ScheduleItems
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
