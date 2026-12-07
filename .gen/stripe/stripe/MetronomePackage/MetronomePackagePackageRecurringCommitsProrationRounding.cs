using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding")]
    public class MetronomePackagePackageRecurringCommitsProrationRounding : stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccess\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess? Access
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice MetronomePackage#invoice}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "invoice", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice? Invoice
        {
            get;
            set;
        }
    }
}
