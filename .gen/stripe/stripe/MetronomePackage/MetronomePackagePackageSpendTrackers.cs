using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "stripe.metronomePackage.MetronomePackagePackageSpendTrackers")]
    public class MetronomePackagePackageSpendTrackers : stripe.MetronomePackage.IMetronomePackagePackageSpendTrackers
    {
        /// <summary>Human-readable identifier, unique per contract.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#alias MetronomePackage#alias}
        /// </remarks>
        [JsiiProperty(name: "alias", typeJson: "{\"primitive\":\"string\"}")]
        public string Alias
        {
            get;
            set;
        }

        private object _applicableSpendSpecifiers;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_spend_specifiers MetronomePackage#applicable_spend_specifiers}.</summary>
        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "applicableSpendSpecifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendTrackersApplicableSpendSpecifiers\"},\"kind\":\"array\"}}]}}")]
        public object ApplicableSpendSpecifiers
        {
            get => _applicableSpendSpecifiers;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers).FullName}[]; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendTrackersApplicableSpendSpecifiers).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _applicableSpendSpecifiers = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#credit_type_id MetronomePackage#credit_type_id}.</summary>
        [JsiiProperty(name: "creditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        public string CreditTypeId
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#reset_frequency MetronomePackage#reset_frequency}.</summary>
        [JsiiProperty(name: "resetFrequency", typeJson: "{\"primitive\":\"string\"}")]
        public string ResetFrequency
        {
            get;
            set;
        }
    }
}
