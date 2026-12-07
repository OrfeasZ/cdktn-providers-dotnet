using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice")]
    public class MetronomePackagePackageRecurringCommitsProrationRoundingInvoice : stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice
    {
        /// <summary>Number of decimal places to round to.</summary>
        /// <remarks>
        /// Applied directly to the stored monetary representation. Negative values round to powers of 10 (e.g., -2 rounds to nearest 100 in the stored unit. For USD, this means rounding to the nearest dollar).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#decimal_places MetronomePackage#decimal_places}
        /// </remarks>
        [JsiiProperty(name: "decimalPlaces", typeJson: "{\"primitive\":\"number\"}")]
        public double DecimalPlaces
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding_method MetronomePackage#rounding_method}.</summary>
        [JsiiProperty(name: "roundingMethod", typeJson: "{\"primitive\":\"string\"}")]
        public string RoundingMethod
        {
            get;
            set;
        }
    }
}
