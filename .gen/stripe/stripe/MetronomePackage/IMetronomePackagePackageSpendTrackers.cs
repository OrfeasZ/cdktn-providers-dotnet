using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageSpendTrackers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendTrackers")]
    public interface IMetronomePackagePackageSpendTrackers
    {
        /// <summary>Human-readable identifier, unique per contract.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#alias MetronomePackage#alias}
        /// </remarks>
        [JsiiProperty(name: "alias", typeJson: "{\"primitive\":\"string\"}")]
        string Alias
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_spend_specifiers MetronomePackage#applicable_spend_specifiers}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "applicableSpendSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers\"},\"kind\":\"array\"}}]}}")]
        object ApplicableSpendSpecifiers
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        string CreditTypeId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#reset_frequency MetronomePackage#reset_frequency}.</summary>
        [JsiiProperty(name: "resetFrequency", typeJson: "{\"primitive\":\"string\"}")]
        string ResetFrequency
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageSpendTrackers), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendTrackers")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Human-readable identifier, unique per contract.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#alias MetronomePackage#alias}
            /// </remarks>
            [JsiiProperty(name: "alias", typeJson: "{\"primitive\":\"string\"}")]
            public string Alias
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_spend_specifiers MetronomePackage#applicable_spend_specifiers}.</summary>
            /// <remarks>
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "applicableSpendSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers\"},\"kind\":\"array\"}}]}}")]
            public object ApplicableSpendSpecifiers
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
            [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
            public string CreditTypeId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#reset_frequency MetronomePackage#reset_frequency}.</summary>
            [JsiiProperty(name: "resetFrequency", typeJson: "{\"primitive\":\"string\"}")]
            public string ResetFrequency
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
