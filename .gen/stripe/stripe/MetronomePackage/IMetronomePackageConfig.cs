using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackageConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackageConfig")]
    public interface IMetronomePackageConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#contract_name MetronomePackage#contract_name}.</summary>
        [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ContractName
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>Typed CreatePackagePayload from the pinned Metronome OpenAPI specification. Use this, request, request_json, or flattened fields exclusively.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#package MetronomePackage#package}
        /// </remarks>
        [JsiiProperty(name: "package", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackage\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackage? Package
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_id MetronomePackage#rate_card_id}.</summary>
        [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateCardId
        {
            get
            {
                return null;
            }
        }

        /// <summary>One monthly prepaid commit; omit for a usage-only package.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_commit MetronomePackage#recurring_commit}
        /// </remarks>
        [JsiiProperty(name: "recurringCommit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackageRecurringCommit\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackageRecurringCommit? RecurringCommit
        {
            get
            {
                return null;
            }
        }

        /// <summary>API-shaped HCL escape hatch. Use package for typed fields.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#request MetronomePackage#request}
        /// </remarks>
        [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, object>? Request
        {
            get
            {
                return null;
            }
        }

        /// <summary>JSON createPackage request escape hatch.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#request_json MetronomePackage#request_json}
        /// </remarks>
        [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RequestJson
        {
            get
            {
                return null;
            }
        }

        /// <summary>Flattened monthly configuration: use Stripe direct billing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#stripe_billing MetronomePackage#stripe_billing}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "stripeBilling", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? StripeBilling
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional duplicate-prevention key, including the package: prefix.</summary>
        /// <remarks>
        /// Omit it for repeatable create/destroy; Metronome generates the package ID stored in state. Explicit keys remain reserved after archive and replacements require a new key. Raw modes put the key inside their payload.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#uniqueness_key MetronomePackage#uniqueness_key}
        /// </remarks>
        [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UniquenessKey
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackageConfig), fullyQualifiedName: "stripe.metronomePackage.MetronomePackageConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackageConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#contract_name MetronomePackage#contract_name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ContractName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Typed CreatePackagePayload from the pinned Metronome OpenAPI specification. Use this, request, request_json, or flattened fields exclusively.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#package MetronomePackage#package}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "package", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackage\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackage? Package
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackage?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_card_id MetronomePackage#rate_card_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateCardId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>One monthly prepaid commit; omit for a usage-only package.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#recurring_commit MetronomePackage#recurring_commit}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "recurringCommit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackageRecurringCommit\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackageRecurringCommit? RecurringCommit
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackageRecurringCommit?>();
            }

            /// <summary>API-shaped HCL escape hatch. Use package for typed fields.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#request MetronomePackage#request}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, object>? Request
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>?>();
            }

            /// <summary>JSON createPackage request escape hatch.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#request_json MetronomePackage#request_json}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RequestJson
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Flattened monthly configuration: use Stripe direct billing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#stripe_billing MetronomePackage#stripe_billing}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "stripeBilling", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? StripeBilling
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Optional duplicate-prevention key, including the package: prefix.</summary>
            /// <remarks>
            /// Omit it for repeatable create/destroy; Metronome generates the package ID stored in state. Explicit keys remain reserved after archive and replacements require a new key. Raw modes put the key inside their payload.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#uniqueness_key MetronomePackage#uniqueness_key}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UniquenessKey
            {
                get => GetInstanceProperty<string?>();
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
