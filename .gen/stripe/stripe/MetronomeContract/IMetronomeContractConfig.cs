using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeContract
{
    [JsiiInterface(nativeType: typeof(IMetronomeContractConfig), fullyQualifiedName: "stripe.metronomeContract.MetronomeContractConfig")]
    public interface IMetronomeContractConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#customer_id MetronomeContract#customer_id}.</summary>
        [JsiiProperty(name: "customerId", typeJson: "{\"primitive\":\"string\"}")]
        string CustomerId
        {
            get;
        }

        /// <summary>RFC 3339 start, aligned to the hour. Equivalent timestamp formatting updates Terraform state without replacing the contract.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#starting_at MetronomeContract#starting_at}
        /// </remarks>
        [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
        string StartingAt
        {
            get;
        }

        /// <summary>Unique 1–128 character key. Replacements require a new key even after archival.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#uniqueness_key MetronomeContract#uniqueness_key}
        /// </remarks>
        [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}")]
        string UniquenessKey
        {
            get;
        }

        /// <summary>Exclusive contract end.</summary>
        /// <remarks>
        /// A new instant uses editContract in place; equivalent timestamp formatting only updates Terraform state. Omitting the field adopts the remote value and does not clear an existing end date; use the explicit editContract action to clear one.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#ending_before MetronomeContract#ending_before}
        /// </remarks>
        [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EndingBefore
        {
            get
            {
                return null;
            }
        }

        /// <summary>Name of a direct contract; cannot be set with package_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#name MetronomeContract#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>Package to provision from. Set exactly one of package_id or rate_card_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#package_id MetronomeContract#package_id}
        /// </remarks>
        [JsiiProperty(name: "packageId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PackageId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Rate card for a direct contract. Set exactly one of package_id or rate_card_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#rate_card_id MetronomeContract#rate_card_id}
        /// </remarks>
        [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateCardId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether contract archival voids finalized invoices. False preserves finalized invoices, but archive still affects draft invoices and prepaid balances.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#void_invoices_on_destroy MetronomeContract#void_invoices_on_destroy}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "voidInvoicesOnDestroy", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? VoidInvoicesOnDestroy
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeContractConfig), fullyQualifiedName: "stripe.metronomeContract.MetronomeContractConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeContract.IMetronomeContractConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#customer_id MetronomeContract#customer_id}.</summary>
            [JsiiProperty(name: "customerId", typeJson: "{\"primitive\":\"string\"}")]
            public string CustomerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>RFC 3339 start, aligned to the hour. Equivalent timestamp formatting updates Terraform state without replacing the contract.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#starting_at MetronomeContract#starting_at}
            /// </remarks>
            [JsiiProperty(name: "startingAt", typeJson: "{\"primitive\":\"string\"}")]
            public string StartingAt
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Unique 1–128 character key. Replacements require a new key even after archival.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#uniqueness_key MetronomeContract#uniqueness_key}
            /// </remarks>
            [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}")]
            public string UniquenessKey
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Exclusive contract end.</summary>
            /// <remarks>
            /// A new instant uses editContract in place; equivalent timestamp formatting only updates Terraform state. Omitting the field adopts the remote value and does not clear an existing end date; use the explicit editContract action to clear one.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#ending_before MetronomeContract#ending_before}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "endingBefore", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EndingBefore
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Name of a direct contract; cannot be set with package_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#name MetronomeContract#name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Package to provision from. Set exactly one of package_id or rate_card_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#package_id MetronomeContract#package_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "packageId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PackageId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Rate card for a direct contract. Set exactly one of package_id or rate_card_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#rate_card_id MetronomeContract#rate_card_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateCardId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether contract archival voids finalized invoices. False preserves finalized invoices, but archive still affects draft invoices and prepaid balances.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_contract#void_invoices_on_destroy MetronomeContract#void_invoices_on_destroy}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "voidInvoicesOnDestroy", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? VoidInvoicesOnDestroy
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
