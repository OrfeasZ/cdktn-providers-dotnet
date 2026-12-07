using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude
    {
        /// <summary>If provided, balances with all the custom fields will not be considered when evaluating threshold billing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_field_filters MetronomePackage#custom_field_filters}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "customFieldFilters", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters\"},\"kind\":\"array\"}}]}}")]
        object CustomFieldFilters
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExclude
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>If provided, balances with all the custom fields will not be considered when evaluating threshold billing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_field_filters MetronomePackage#custom_field_filters}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "customFieldFilters", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersExcludeCustomFieldFilters\"},\"kind\":\"array\"}}]}}")]
            public object CustomFieldFilters
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
