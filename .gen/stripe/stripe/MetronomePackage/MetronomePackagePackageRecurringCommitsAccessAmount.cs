using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsAccessAmount")]
    public class MetronomePackagePackageRecurringCommitsAccessAmount : stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsAccessAmount
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}.</summary>
        [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
        public double UnitPrice
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>Defaults to USD (cents) if not passed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CreditTypeId
        {
            get;
            set;
        }

        /// <summary>This field is required unless a subscription is attached via `subscription_config`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Quantity
        {
            get;
            set;
        }
    }
}
