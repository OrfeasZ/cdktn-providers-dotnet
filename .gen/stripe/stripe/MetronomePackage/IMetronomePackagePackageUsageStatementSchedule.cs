using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageUsageStatementSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule")]
    public interface IMetronomePackagePackageUsageStatementSchedule
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#frequency MetronomePackage#frequency}.</summary>
        [JsiiProperty(name: "frequency", typeJson: "{\"primitive\":\"string\"}")]
        string Frequency
        {
            get;
        }

        /// <summary>If not provided, defaults to the first day of the month.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#day MetronomePackage#day}
        /// </remarks>
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Day
        {
            get
            {
                return null;
            }
        }

        /// <summary>The offset at which Metronome should start generating usage invoices, relative to the contract start date.</summary>
        /// <remarks>
        /// If unspecified, contract start date will be used. This is useful to set if you want to import historical invoices via our 'Create Historical Invoices' API rather than having Metronome automatically generate them.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_generation_starting_at_offset MetronomePackage#invoice_generation_starting_at_offset}
        /// </remarks>
        [JsiiProperty(name: "invoiceGenerationStartingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageUsageStatementScheduleInvoiceGenerationStartingAtOffset\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageUsageStatementScheduleInvoiceGenerationStartingAtOffset? InvoiceGenerationStartingAtOffset
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageUsageStatementSchedule), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageUsageStatementSchedule")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageUsageStatementSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#frequency MetronomePackage#frequency}.</summary>
            [JsiiProperty(name: "frequency", typeJson: "{\"primitive\":\"string\"}")]
            public string Frequency
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>If not provided, defaults to the first day of the month.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#day MetronomePackage#day}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Day
            {
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageUsageStatementScheduleInvoiceGenerationStartingAtOffset?>();
            }
        }
    }
}
