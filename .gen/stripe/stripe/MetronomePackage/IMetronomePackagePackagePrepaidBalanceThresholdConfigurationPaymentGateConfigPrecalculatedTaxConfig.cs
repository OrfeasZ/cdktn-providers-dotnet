using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig
    {
        /// <summary>Amount of tax to be applied.</summary>
        /// <remarks>
        /// This should be in the same currency and denomination  as the commit's invoice schedule
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_amount MetronomePackage#tax_amount}
        /// </remarks>
        [JsiiProperty(name: "taxAmount", typeJson: "{\"primitive\":\"number\"}")]
        double TaxAmount
        {
            get;
        }

        /// <summary>Name of the tax to be applied. This may be used in an invoice line item description.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_name MetronomePackage#tax_name}
        /// </remarks>
        [JsiiProperty(name: "taxName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TaxName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Amount of tax to be applied.</summary>
            /// <remarks>
            /// This should be in the same currency and denomination  as the commit's invoice schedule
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_amount MetronomePackage#tax_amount}
            /// </remarks>
            [JsiiProperty(name: "taxAmount", typeJson: "{\"primitive\":\"number\"}")]
            public double TaxAmount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Name of the tax to be applied. This may be used in an invoice line item description.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#tax_name MetronomePackage#tax_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "taxName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TaxName
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
