using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCommitsAccessAmount), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsAccessAmount")]
    public interface IMetronomePackagePackageRecurringCommitsAccessAmount
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}.</summary>
        [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
        double UnitPrice
        {
            get;
        }

        /// <summary>Indicates how the balance of child commits is drawn down.</summary>
        /// <remarks>
        /// <c>SPEND</c> deducts the dollar cost of usage. <c>QUANTITY</c> deducts the number of units used.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_type MetronomePackage#access_type}
        /// </remarks>
        [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AccessType
        {
            get
            {
                return null;
            }
        }

        /// <summary>Defaults to USD (cents) if not passed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}
        /// </remarks>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CreditTypeId
        {
            get
            {
                return null;
            }
        }

        /// <summary>This field is required unless a subscription is attached via `subscription_config`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
        /// </remarks>
        [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Quantity
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCommitsAccessAmount), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsAccessAmount")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsAccessAmount
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}.</summary>
            [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
            public double UnitPrice
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Indicates how the balance of child commits is drawn down.</summary>
            /// <remarks>
            /// <c>SPEND</c> deducts the dollar cost of usage. <c>QUANTITY</c> deducts the number of units used.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_type MetronomePackage#access_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "accessType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AccessType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Defaults to USD (cents) if not passed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CreditTypeId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>This field is required unless a subscription is attached via `subscription_config`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Quantity
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
