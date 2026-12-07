using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerCommit
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessSchedule")]
    public class MetronomeCustomerCommitAccessSchedule : stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessSchedule
    {
        /// <summary>SPEND or QUANTITY.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#access_type MetronomeCustomerCommit#access_type}
        /// </remarks>
        [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}")]
        public string AccessType
        {
            get;
            set;
        }

        /// <summary>Pricing unit ID for this balance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#credit_type_id MetronomeCustomerCommit#credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        public string CreditTypeId
        {
            get;
            set;
        }

        private object _scheduleItems;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_commit#schedule_items MetronomeCustomerCommit#schedule_items}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "scheduleItems", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomeCustomerCommit.MetronomeCustomerCommitAccessScheduleScheduleItems\"},\"kind\":\"array\"}}]}}")]
        public object ScheduleItems
        {
            get => _scheduleItems;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems).FullName}[]; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomeCustomerCommit.IMetronomeCustomerCommitAccessScheduleScheduleItems).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _scheduleItems = value;
            }
        }
    }
}
