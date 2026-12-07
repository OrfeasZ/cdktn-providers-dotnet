using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageRecurringCommitsProrationRounding), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding")]
    public interface IMetronomePackagePackageRecurringCommitsProrationRounding
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
        [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccess\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess? Access
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice MetronomePackage#invoice}.</summary>
        [JsiiProperty(name: "invoice", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice? Invoice
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageRecurringCommitsProrationRounding), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access MetronomePackage#access}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccess\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess? Access
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice MetronomePackage#invoice}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "invoice", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice? Invoice
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice?>();
            }
        }
    }
}
