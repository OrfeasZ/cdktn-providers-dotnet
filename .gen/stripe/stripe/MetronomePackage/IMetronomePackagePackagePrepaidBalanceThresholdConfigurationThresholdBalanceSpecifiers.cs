using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers
    {
        /// <summary>If any of the exclude specifier is met, the balance is not considered when evaluating threshold billing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#exclude MetronomePackage#exclude}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "exclude", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude\"},\"kind\":\"array\"}}]}}")]
        object Exclude
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>If any of the exclude specifier is met, the balance is not considered when evaluating threshold billing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#exclude MetronomePackage#exclude}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "exclude", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude\"},\"kind\":\"array\"}}]}}")]
            public object Exclude
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
