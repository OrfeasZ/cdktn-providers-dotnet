using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration
    {
        /// <summary>The fraction of the original amount that the customer pays after applying the discount.</summary>
        /// <remarks>
        /// For example, 0.85 means the customer pays 85% of the original amount (a 15% discount).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_fraction MetronomePackage#payment_fraction}
        /// </remarks>
        [JsiiProperty(name: "paymentFraction", typeJson: "{\"primitive\":\"number\"}")]
        double PaymentFraction
        {
            get;
        }

        /// <summary>If provided, the discount stops applying once the spend tracker has accumulated this much spend in the billing period.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#cap MetronomePackage#cap}
        /// </remarks>
        [JsiiProperty(name: "cap", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap? Cap
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The fraction of the original amount that the customer pays after applying the discount.</summary>
            /// <remarks>
            /// For example, 0.85 means the customer pays 85% of the original amount (a 15% discount).
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#payment_fraction MetronomePackage#payment_fraction}
            /// </remarks>
            [JsiiProperty(name: "paymentFraction", typeJson: "{\"primitive\":\"number\"}")]
            public double PaymentFraction
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>If provided, the discount stops applying once the spend tracker has accumulated this much spend in the billing period.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#cap MetronomePackage#cap}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cap", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap? Cap
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap?>();
            }
        }
    }
}
