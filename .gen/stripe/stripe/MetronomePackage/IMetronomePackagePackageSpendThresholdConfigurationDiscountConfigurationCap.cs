using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap")]
    public interface IMetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap
    {
        /// <summary>Accumulated spend ceiling above which the discount stops applying.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#amount MetronomePackage#amount}
        /// </remarks>
        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        double Amount
        {
            get;
        }

        /// <summary>Alias of the spend tracker this cap is measured against.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_tracker_alias MetronomePackage#spend_tracker_alias}
        /// </remarks>
        [JsiiProperty(name: "spendTrackerAlias", typeJson: "{\"primitive\":\"string\"}")]
        string SpendTrackerAlias
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationCap
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Accumulated spend ceiling above which the discount stops applying.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#amount MetronomePackage#amount}
            /// </remarks>
            [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
            public double Amount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Alias of the spend tracker this cap is measured against.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_tracker_alias MetronomePackage#spend_tracker_alias}
            /// </remarks>
            [JsiiProperty(name: "spendTrackerAlias", typeJson: "{\"primitive\":\"string\"}")]
            public string SpendTrackerAlias
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
