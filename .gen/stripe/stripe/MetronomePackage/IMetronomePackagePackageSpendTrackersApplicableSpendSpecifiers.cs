using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers")]
    public interface IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#sources MetronomePackage#sources}.</summary>
        [JsiiProperty(name: "sources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Sources
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_type MetronomePackage#spend_type}.</summary>
        [JsiiProperty(name: "spendType", typeJson: "{\"primitive\":\"string\"}")]
        string SpendType
        {
            get;
        }

        /// <summary>Filter by whether the spend was discounted. Defaults to ANY if omitted.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discounted MetronomePackage#discounted}
        /// </remarks>
        [JsiiProperty(name: "discounted", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Discounted
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#sources MetronomePackage#sources}.</summary>
            [JsiiProperty(name: "sources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Sources
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#spend_type MetronomePackage#spend_type}.</summary>
            [JsiiProperty(name: "spendType", typeJson: "{\"primitive\":\"string\"}")]
            public string SpendType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Filter by whether the spend was discounted. Defaults to ANY if omitted.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#discounted MetronomePackage#discounted}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "discounted", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Discounted
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
