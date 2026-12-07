using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers")]
    public interface IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers
    {
        /// <summary>If provided, the specifier will not apply to product usage that matches the inclusion criteria and any of the excluding values.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#exclude MetronomePackage#exclude}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiersExclude" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "exclude", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiersExclude\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Exclude
        {
            get
            {
                return null;
            }
        }

        /// <summary>If provided, the specifier will apply to product usage with these set of presentation group values.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#presentation_group_values MetronomePackage#presentation_group_values}
        /// </remarks>
        [JsiiProperty(name: "presentationGroupValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? PresentationGroupValues
        {
            get
            {
                return null;
            }
        }

        /// <summary>If provided, the specifier will apply to product usage with these set of pricing group values.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#pricing_group_values MetronomePackage#pricing_group_values}
        /// </remarks>
        [JsiiProperty(name: "pricingGroupValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? PricingGroupValues
        {
            get
            {
                return null;
            }
        }

        /// <summary>If provided, the specifier will only apply to the product with the specified ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
        /// </remarks>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ProductId
        {
            get
            {
                return null;
            }
        }

        /// <summary>If provided, the specifier will only apply to products with all the specified tags.</summary>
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

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiers
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>If provided, the specifier will not apply to product usage that matches the inclusion criteria and any of the excluding values.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#exclude MetronomePackage#exclude}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiersExclude" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "exclude", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitSpecifiersExclude\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Exclude
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>If provided, the specifier will apply to product usage with these set of presentation group values.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#presentation_group_values MetronomePackage#presentation_group_values}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "presentationGroupValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? PresentationGroupValues
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>If provided, the specifier will apply to product usage with these set of pricing group values.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#pricing_group_values MetronomePackage#pricing_group_values}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "pricingGroupValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? PricingGroupValues
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>If provided, the specifier will only apply to the product with the specified ID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ProductId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>If provided, the specifier will only apply to products with all the specified tags.</summary>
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
