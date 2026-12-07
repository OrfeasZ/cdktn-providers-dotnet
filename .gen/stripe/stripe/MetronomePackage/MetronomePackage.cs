using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package stripe_metronome_package}.</summary>
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackage), fullyQualifiedName: "stripe.metronomePackage.MetronomePackage", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"optional\":true,\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackageConfig\"}}]")]
    public class MetronomePackage : Io.Cdktn.TerraformResource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package stripe_metronome_package} Resource.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public MetronomePackage(Constructs.Construct scope, string id, stripe.MetronomePackage.IMetronomePackageConfig? config = null): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, stripe.MetronomePackage.IMetronomePackageConfig? config = null)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackage(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackage(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a MetronomePackage resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the MetronomePackage to import.</param>
        /// <param name="importFromId">The id of the existing MetronomePackage that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the MetronomePackage to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the MetronomePackage to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing MetronomePackage that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the MetronomePackage to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(stripe.MetronomePackage.MetronomePackage), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
        }

        [JsiiMethod(name: "putPackage", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackage\"}}]")]
        public virtual void PutPackage(stripe.MetronomePackage.IMetronomePackagePackage @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackage)}, new object[]{@value});
        }

        [JsiiMethod(name: "putRecurringCommit", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackageRecurringCommit\"}}]")]
        public virtual void PutRecurringCommit(stripe.MetronomePackage.IMetronomePackageRecurringCommit @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackageRecurringCommit)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetContractName")]
        public virtual void ResetContractName()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetName")]
        public virtual void ResetName()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetPackage")]
        public virtual void ResetPackage()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRateCardId")]
        public virtual void ResetRateCardId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRecurringCommit")]
        public virtual void ResetRecurringCommit()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRequest")]
        public virtual void ResetRequest()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRequestJson")]
        public virtual void ResetRequestJson()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetStripeBilling")]
        public virtual void ResetStripeBilling()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetUniquenessKey")]
        public virtual void ResetUniquenessKey()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "synthesizeAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiMethod(name: "synthesizeHclAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeHclAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiProperty(name: "tfResourceType", typeJson: "{\"primitive\":\"string\"}")]
        public static string TfResourceType
        {
            get;
        }
        = GetStaticProperty<string>(typeof(stripe.MetronomePackage.MetronomePackage))!;

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "package", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageOutputReference Package
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageOutputReference>()!;
        }

        [JsiiProperty(name: "recurringCommit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackageRecurringCommitOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackageRecurringCommitOutputReference RecurringCommit
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackageRecurringCommitOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "contractNameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? ContractNameInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "nameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? NameInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackage" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "packageInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackage\"}]}}", isOptional: true)]
        public virtual object? PackageInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "rateCardIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RateCardIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackageRecurringCommit" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recurringCommitInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackageRecurringCommit\"}]}}", isOptional: true)]
        public virtual object? RecurringCommitInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "requestInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        public virtual System.Collections.Generic.IDictionary<string, object>? RequestInput
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "requestJsonInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RequestJsonInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "stripeBillingInput", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public virtual object? StripeBillingInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "uniquenessKeyInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? UniquenessKeyInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "contractName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ContractName
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Name
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "rateCardId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RateCardId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}")]
        public virtual System.Collections.Generic.IDictionary<string, object> Request
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RequestJson
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "stripeBilling", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public virtual object StripeBilling
        {
            get => GetInstanceProperty<object>()!;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }

        [JsiiProperty(name: "uniquenessKey", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string UniquenessKey
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
