using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCredit
{
    [JsiiInterface(nativeType: typeof(IMetronomeCustomerCreditAccessSchedule), fullyQualifiedName: "stripe.metronomeCustomerCredit.MetronomeCustomerCreditAccessSchedule")]
    public interface IMetronomeCustomerCreditAccessSchedule
    {
        /// <summary>SPEND or QUANTITY.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#access_type MetronomeCustomerCredit#access_type}
        /// </remarks>
        [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}")]
        string AccessType
        {
            get;
        }

        /// <summary>Pricing unit ID for this balance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#credit_type_id MetronomeCustomerCredit#credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        string CreditTypeId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#schedule_items MetronomeCustomerCredit#schedule_items}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeCustomerCredit.IMetronomeCustomerCreditAccessScheduleScheduleItems" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeCustomerCredit.MetronomeCustomerCreditAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
        object ScheduleItems
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeCustomerCreditAccessSchedule), fullyQualifiedName: "stripe.metronomeCustomerCredit.MetronomeCustomerCreditAccessSchedule")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeCustomerCredit.IMetronomeCustomerCreditAccessSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>SPEND or QUANTITY.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#access_type MetronomeCustomerCredit#access_type}
            /// </remarks>
            [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}")]
            public string AccessType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Pricing unit ID for this balance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#credit_type_id MetronomeCustomerCredit#credit_type_id}
            /// </remarks>
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
            public string CreditTypeId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_credit#schedule_items MetronomeCustomerCredit#schedule_items}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeCustomerCredit.IMetronomeCustomerCreditAccessScheduleScheduleItems" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeCustomerCredit.MetronomeCustomerCreditAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
            public object ScheduleItems
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
