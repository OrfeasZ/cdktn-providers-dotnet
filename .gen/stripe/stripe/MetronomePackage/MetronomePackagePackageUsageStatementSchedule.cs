using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule")]
    public class MetronomePackagePackageUsageStatementSchedule : stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#frequency MetronomePackage#frequency}.</summary>
        [JsiiProperty(name: "frequency", typeJson: "{\"primitive\":\"string\"}")]
        public string Frequency
        {
            get;
            set;
        }

        /// <summary>If not provided, defaults to the first day of the month.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#day MetronomePackage#day}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Day
        {
            get;
            set;
        }

        /// <summary>The offset at which Metronome should start generating usage invoices, relative to the contract start date.</summary>
        /// <remarks>
        /// If unspecified, contract start date will be used. This is useful to set if you want to import historical invoices via our 'Create Historical Invoices' API rather than having Metronome automatically generate them.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_generation_starting_at_offset MetronomePackage#invoice_generation_starting_at_offset}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "invoiceGenerationStartingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageUsageStatementScheduleInvoiceGenerationStartingAtOffset\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageUsageStatementScheduleInvoiceGenerationStartingAtOffset? InvoiceGenerationStartingAtOffset
        {
            get;
            set;
        }
    }
}
