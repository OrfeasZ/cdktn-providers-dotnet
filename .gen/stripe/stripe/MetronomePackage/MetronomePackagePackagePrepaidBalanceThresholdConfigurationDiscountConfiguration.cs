using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration : stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration
    {
        /// <summary>The fraction of the original amount that the customer pays after applying the discount.</summary>
        /// <remarks>
        /// For example, 0.85 means the customer pays 85% of the original amount (a 15% discount).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_fraction MetronomePackage#payment_fraction}
        /// </remarks>
        [JsiiProperty(name: "paymentFraction", typeJson: "{\"primitive\":\"number\"}")]
        public double PaymentFraction
        {
            get;
            set;
        }

        /// <summary>If provided, the discount stops applying once the spend tracker has accumulated this much spend in the billing period.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#cap MetronomePackage#cap}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "cap", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap? Cap
        {
            get;
            set;
        }
    }
}
