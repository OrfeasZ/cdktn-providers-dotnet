using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCreditsProrationRounding), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding")]
    public interface IMetronomePackagePackageRecurringCreditsProrationRounding
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
        [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingAccess\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRoundingAccess? Access
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCreditsProrationRounding), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingAccess\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRoundingAccess? Access
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRoundingAccess?>();
            }
        }
    }
}
