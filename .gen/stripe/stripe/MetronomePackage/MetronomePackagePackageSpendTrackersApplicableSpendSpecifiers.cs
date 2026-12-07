using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers")]
    public class MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers : stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#sources MetronomePackage#sources}.</summary>
        [JsiiProperty(name: "sources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] Sources
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_type MetronomePackage#spend_type}.</summary>
        [JsiiProperty(name: "spendType", typeJson: "{\"primitive\":\"string\"}")]
        public string SpendType
        {
            get;
            set;
        }

        /// <summary>Filter by whether the spend was discounted. Defaults to ANY if omitted.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discounted MetronomePackage#discounted}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "discounted", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Discounted
        {
            get;
            set;
        }
    }
}
