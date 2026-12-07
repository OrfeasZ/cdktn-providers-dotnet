using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeOffsetNotification
{
    [JsiiInterface(nativeType: typeof(IMetronomeOffsetNotificationPolicy), fullyQualifiedName: "stripe.metronomeOffsetNotification.MetronomeOffsetNotificationPolicy")]
    public interface IMetronomeOffsetNotificationPolicy
    {
        /// <summary>ISO-8601 duration; negative for before the event. Changes replace the configuration because the current edit endpoint rejects offset policies.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#offset MetronomeOffsetNotification#offset}
        /// </remarks>
        [JsiiProperty(name: "offset", typeJson: "{\"primitive\":\"string\"}")]
        string Offset
        {
            get;
        }

        /// <summary>Lifecycle event type from LifecycleEventOffsetPolicy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#type MetronomeOffsetNotification#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeOffsetNotificationPolicy), fullyQualifiedName: "stripe.metronomeOffsetNotification.MetronomeOffsetNotificationPolicy")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeOffsetNotification.IMetronomeOffsetNotificationPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>ISO-8601 duration; negative for before the event. Changes replace the configuration because the current edit endpoint rejects offset policies.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#offset MetronomeOffsetNotification#offset}
            /// </remarks>
            [JsiiProperty(name: "offset", typeJson: "{\"primitive\":\"string\"}")]
            public string Offset
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Lifecycle event type from LifecycleEventOffsetPolicy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_offset_notification#type MetronomeOffsetNotification#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
