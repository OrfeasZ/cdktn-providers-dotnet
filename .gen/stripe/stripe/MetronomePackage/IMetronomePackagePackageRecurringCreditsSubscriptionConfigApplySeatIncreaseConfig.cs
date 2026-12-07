using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig")]
    public interface IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig
    {
        /// <summary>Indicates whether a mid-period seat increase should be prorated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_prorated MetronomePackage#is_prorated}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isProrated", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object IsProrated
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfigApplySeatIncreaseConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Indicates whether a mid-period seat increase should be prorated.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_prorated MetronomePackage#is_prorated}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "isProrated", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object IsProrated
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
