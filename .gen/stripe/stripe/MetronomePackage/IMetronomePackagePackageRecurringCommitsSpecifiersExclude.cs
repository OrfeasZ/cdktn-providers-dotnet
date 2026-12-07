using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCommitsSpecifiersExclude), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSpecifiersExclude")]
    public interface IMetronomePackagePackageRecurringCommitsSpecifiersExclude
    {
        /// <summary>If provided, the specifier will not apply to products with all the specified tags.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_tags MetronomePackage#product_tags}
        /// </remarks>
        [JsiiProperty(name: "productTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ProductTags
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCommitsSpecifiersExclude), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsSpecifiersExclude")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsSpecifiersExclude
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>If provided, the specifier will not apply to products with all the specified tags.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_tags MetronomePackage#product_tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "productTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ProductTags
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
