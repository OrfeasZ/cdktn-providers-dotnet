using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig
    {
        /// <summary>Amount of tax to be applied.</summary>
        /// <remarks>
        /// This should be in the same currency and denomination  as the commit's invoice schedule
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_amount MetronomePackage#tax_amount}
        /// </remarks>
        [JsiiProperty(name: "taxAmount", typeJson: "{\"primitive\":\"number\"}")]
        public double TaxAmount
        {
            get;
            set;
        }

        /// <summary>Name of the tax to be applied. This may be used in an invoice line item description.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_name MetronomePackage#tax_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "taxName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TaxName
        {
            get;
            set;
        }
    }
}
