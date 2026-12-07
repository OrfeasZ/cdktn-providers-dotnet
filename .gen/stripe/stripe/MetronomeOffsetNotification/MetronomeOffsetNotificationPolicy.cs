using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeOffsetNotification
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomeOffsetNotification.MetronomeOffsetNotificationPolicy")]
    public class MetronomeOffsetNotificationPolicy : stripe.MetronomeOffsetNotification.IMetronomeOffsetNotificationPolicy
    {
        /// <summary>ISO-8601 duration; negative for before the event. Changes replace the configuration because the current edit endpoint rejects offset policies.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#offset MetronomeOffsetNotification#offset}
        /// </remarks>
        [JsiiProperty(name: "offset", typeJson: "{\"primitive\":\"string\"}")]
        public string Offset
        {
            get;
            set;
        }

        /// <summary>Lifecycle event type from LifecycleEventOffsetPolicy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#type MetronomeOffsetNotification#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
