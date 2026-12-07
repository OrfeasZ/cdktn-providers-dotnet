using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCreditsProrationRoundingAccess), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingAccess")]
    public interface IMetronomePackagePackageRecurringCreditsProrationRoundingAccess
    {
        /// <summary>Number of decimal places to round to.</summary>
        /// <remarks>
        /// Applied directly to the stored monetary representation. Negative values round to powers of 10 (e.g., -2 rounds to nearest 100 in the stored unit. For USD, this means rounding to the nearest dollar).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#decimal_places MetronomePackage#decimal_places}
        /// </remarks>
        [JsiiProperty(name: "decimalPlaces", typeJson: "{\"primitive\":\"number\"}")]
        double DecimalPlaces
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding_method MetronomePackage#rounding_method}.</summary>
        [JsiiProperty(name: "roundingMethod", typeJson: "{\"primitive\":\"string\"}")]
        string RoundingMethod
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCreditsProrationRoundingAccess), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingAccess")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRoundingAccess
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Number of decimal places to round to.</summary>
            /// <remarks>
            /// Applied directly to the stored monetary representation. Negative values round to powers of 10 (e.g., -2 rounds to nearest 100 in the stored unit. For USD, this means rounding to the nearest dollar).
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#decimal_places MetronomePackage#decimal_places}
            /// </remarks>
            [JsiiProperty(name: "decimalPlaces", typeJson: "{\"primitive\":\"number\"}")]
            public double DecimalPlaces
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding_method MetronomePackage#rounding_method}.</summary>
            [JsiiProperty(name: "roundingMethod", typeJson: "{\"primitive\":\"string\"}")]
            public string RoundingMethod
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
