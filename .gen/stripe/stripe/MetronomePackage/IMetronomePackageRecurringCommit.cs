using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackageRecurringCommit), fullyQualifiedName: "stripe.metronomePackage.MetronomePackageRecurringCommit")]
    public interface IMetronomePackageRecurringCommit
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}.</summary>
        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] ApplicableProductIds
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        string CreditTypeId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#fixed_product_id MetronomePackage#fixed_product_id}.</summary>
        [JsiiProperty(name: "fixedProductId", typeJson: "{\"primitive\":\"string\"}")]
        string FixedProductId
        {
            get;
        }

        /// <summary>Number of monthly periods before each grant expires.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#grant_duration_periods MetronomePackage#grant_duration_periods}
        /// </remarks>
        [JsiiProperty(name: "grantDurationPeriods", typeJson: "{\"primitive\":\"number\"}")]
        double GrantDurationPeriods
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#monthly_grant_cents MetronomePackage#monthly_grant_cents}.</summary>
        [JsiiProperty(name: "monthlyGrantCents", typeJson: "{\"primitive\":\"number\"}")]
        double MonthlyGrantCents
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#monthly_price_cents MetronomePackage#monthly_price_cents}.</summary>
        [JsiiProperty(name: "monthlyPriceCents", typeJson: "{\"primitive\":\"number\"}")]
        double MonthlyPriceCents
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Use 10 so monthly grants spend before runtime top-ups at 100.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        double Priority
        {
            get;
        }

        /// <summary>Fraction of unused grant that rolls over on contract transition, from 0 to 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
        /// </remarks>
        [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}")]
        double RolloverFraction
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackageRecurringCommit), fullyQualifiedName: "stripe.metronomePackage.MetronomePackageRecurringCommit")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackageRecurringCommit
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}.</summary>
            [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] ApplicableProductIds
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
            public string CreditTypeId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#fixed_product_id MetronomePackage#fixed_product_id}.</summary>
            [JsiiProperty(name: "fixedProductId", typeJson: "{\"primitive\":\"string\"}")]
            public string FixedProductId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Number of monthly periods before each grant expires.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#grant_duration_periods MetronomePackage#grant_duration_periods}
            /// </remarks>
            [JsiiProperty(name: "grantDurationPeriods", typeJson: "{\"primitive\":\"number\"}")]
            public double GrantDurationPeriods
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#monthly_grant_cents MetronomePackage#monthly_grant_cents}.</summary>
            [JsiiProperty(name: "monthlyGrantCents", typeJson: "{\"primitive\":\"number\"}")]
            public double MonthlyGrantCents
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#monthly_price_cents MetronomePackage#monthly_price_cents}.</summary>
            [JsiiProperty(name: "monthlyPriceCents", typeJson: "{\"primitive\":\"number\"}")]
            public double MonthlyPriceCents
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Use 10 so monthly grants spend before runtime top-ups at 100.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
            /// </remarks>
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
            public double Priority
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Fraction of unused grant that rolls over on contract transition, from 0 to 1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
            /// </remarks>
            [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}")]
            public double RolloverFraction
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
