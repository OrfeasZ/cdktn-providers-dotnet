using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageAliases")]
    public class MetronomePackagePackageAliases : stripe.MetronomePackage.IMetronomePackagePackageAliases
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#ending_before MetronomePackage#ending_before}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EndingBefore
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#starting_at MetronomePackage#starting_at}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StartingAt
        {
            get;
            set;
        }
    }
}
