using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration")]
    public class MetronomePackagePackageSubscriptionsProration : stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration
    {
        /// <summary>Indicates how mid-period quantity adjustments are invoiced.</summary>
        /// <remarks>
        /// <strong>BILL_IMMEDIATELY</strong>: Only available when collection schedule is <c>ADVANCE</c>. The quantity increase will be billed immediately on the scheduled date.
        /// <strong>BILL_ON_NEXT_COLLECTION_DATE</strong>: The quantity increase will be billed for in-arrears at the end of the period.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_behavior MetronomePackage#invoice_behavior}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "invoiceBehavior", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? InvoiceBehavior
        {
            get;
            set;
        }

        private object? _isProrated;

        /// <summary>Indicates if the partial period will be prorated or charged a full amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_prorated MetronomePackage#is_prorated}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "isProrated", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? IsProrated
        {
            get => _isProrated;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _isProrated = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding MetronomePackage#rounding}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "rounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProrationRounding\"}", isOptional: true)]
        public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProrationRounding? Rounding
        {
            get;
            set;
        }
    }
}
