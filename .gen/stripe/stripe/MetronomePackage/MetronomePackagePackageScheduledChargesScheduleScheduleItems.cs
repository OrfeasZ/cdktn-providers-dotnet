using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageScheduledChargesScheduleScheduleItems")]
    public class MetronomePackagePackageScheduledChargesScheduleScheduleItems : stripe.MetronomePackage.IMetronomePackagePackageScheduledChargesScheduleScheduleItems
    {
        /// <summary>Date relative to the contract start date.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#date_offset MetronomePackage#date_offset}
        /// </remarks>
        [JsiiProperty(name: "dateOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageScheduledChargesScheduleScheduleItemsDateOffset\"}")]
        public stripe.MetronomePackage.IMetronomePackagePackageScheduledChargesScheduleScheduleItemsDateOffset DateOffset
        {
            get;
            set;
        }

        /// <summary>Quantity for the charge. Will be multiplied by unit_price to determine the amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#quantity MetronomePackage#quantity}
        /// </remarks>
        [JsiiProperty(name: "quantity", typeJson: "{\"primitive\":\"number\"}")]
        public double Quantity
        {
            get;
            set;
        }

        /// <summary>Unit price for the charge. Will be multiplied by quantity to determine the amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#unit_price MetronomePackage#unit_price}
        /// </remarks>
        [JsiiProperty(name: "unitPrice", typeJson: "{\"primitive\":\"number\"}")]
        public double UnitPrice
        {
            get;
            set;
        }
    }
}
