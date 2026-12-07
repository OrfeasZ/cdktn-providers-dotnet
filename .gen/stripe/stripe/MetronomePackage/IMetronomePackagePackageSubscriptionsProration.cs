using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSubscriptionsProration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration")]
    public interface IMetronomePackagePackageSubscriptionsProration
    {
        /// <summary>Indicates how mid-period quantity adjustments are invoiced.</summary>
        /// <remarks>
        /// <strong>BILL_IMMEDIATELY</strong>: Only available when collection schedule is <c>ADVANCE</c>. The quantity increase will be billed immediately on the scheduled date.
        /// <strong>BILL_ON_NEXT_COLLECTION_DATE</strong>: The quantity increase will be billed for in-arrears at the end of the period.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_behavior MetronomePackage#invoice_behavior}
        /// </remarks>
        [JsiiProperty(name: "invoiceBehavior", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? InvoiceBehavior
        {
            get
            {
                return null;
            }
        }

        /// <summary>Indicates if the partial period will be prorated or charged a full amount.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_prorated MetronomePackage#is_prorated}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isProrated", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IsProrated
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding MetronomePackage#rounding}.</summary>
        [JsiiProperty(name: "rounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProrationRounding\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProrationRounding? Rounding
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSubscriptionsProration), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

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
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Indicates if the partial period will be prorated or charged a full amount.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#is_prorated MetronomePackage#is_prorated}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "isProrated", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? IsProrated
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rounding MetronomePackage#rounding}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "rounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProrationRounding\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProrationRounding? Rounding
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProrationRounding?>();
            }
        }
    }
}
