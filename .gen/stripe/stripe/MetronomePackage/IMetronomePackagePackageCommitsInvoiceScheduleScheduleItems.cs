using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageCommitsInvoiceScheduleScheduleItems), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceScheduleScheduleItems")]
    public interface IMetronomePackagePackageCommitsInvoiceScheduleScheduleItems
    {
        /// <summary>Date relative to the contract start date.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#date_offset MetronomePackage#date_offset}
        /// </remarks>
        [JsiiProperty(name: "dateOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceScheduleScheduleItemsDateOffset\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceScheduleScheduleItemsDateOffset DateOffset
        {
            get;
        }

        /// <summary>Quantity for the charge. Will be multiplied by unit_price to determine the amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
        /// </remarks>
        [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}")]
        double Quantity
        {
            get;
        }

        /// <summary>Unit price for the charge. Will be multiplied by quantity to determine the amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}
        /// </remarks>
        [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
        double UnitPrice
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageCommitsInvoiceScheduleScheduleItems), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceScheduleScheduleItems")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceScheduleScheduleItems
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Date relative to the contract start date.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#date_offset MetronomePackage#date_offset}
            /// </remarks>
            [JsiiProperty(name: "dateOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceScheduleScheduleItemsDateOffset\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceScheduleScheduleItemsDateOffset DateOffset
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceScheduleScheduleItemsDateOffset>()!;
            }

            /// <summary>Quantity for the charge. Will be multiplied by unit_price to determine the amount.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
            /// </remarks>
            [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}")]
            public double Quantity
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Unit price for the charge. Will be multiplied by quantity to determine the amount.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}
            /// </remarks>
            [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
            public double UnitPrice
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
