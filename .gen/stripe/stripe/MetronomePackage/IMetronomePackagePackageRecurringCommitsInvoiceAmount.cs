using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCommitsInvoiceAmount), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsInvoiceAmount")]
    public interface IMetronomePackagePackageRecurringCommitsInvoiceAmount
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        string CreditTypeId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}.</summary>
        [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}")]
        double Quantity
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}.</summary>
        [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
        double UnitPrice
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCommitsInvoiceAmount), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsInvoiceAmount")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsInvoiceAmount
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
            public string CreditTypeId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}.</summary>
            [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}")]
            public double Quantity
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}.</summary>
            [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
            public double UnitPrice
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
