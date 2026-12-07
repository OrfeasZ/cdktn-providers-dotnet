using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding")]
    public class MetronomePackagePackageRecurringCreditsProrationRounding : stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingAccess\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRoundingAccess? Access
        {
            get;
            set;
        }
    }
}
