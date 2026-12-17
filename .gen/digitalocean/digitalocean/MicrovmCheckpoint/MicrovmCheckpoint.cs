using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint digitalocean_microvm_checkpoint}.</summary>
    [JsiiClass(nativeType: typeof(digitalocean.MicrovmCheckpoint.MicrovmCheckpoint), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpoint", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"optional\":true,\"type\":{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointConfig\"}}]")]
    public class MicrovmCheckpoint : Io.Cdktn.TerraformResource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint digitalocean_microvm_checkpoint} Resource.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public MicrovmCheckpoint(Constructs.Construct scope, string id, digitalocean.MicrovmCheckpoint.IMicrovmCheckpointConfig? config = null): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, digitalocean.MicrovmCheckpoint.IMicrovmCheckpointConfig? config = null)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MicrovmCheckpoint(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MicrovmCheckpoint(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a MicrovmCheckpoint resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the MicrovmCheckpoint to import.</param>
        /// <param name="importFromId">The id of the existing MicrovmCheckpoint that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the MicrovmCheckpoint to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the MicrovmCheckpoint to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing MicrovmCheckpoint that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the MicrovmCheckpoint to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(digitalocean.MicrovmCheckpoint.MicrovmCheckpoint), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
        }

        [JsiiMethod(name: "putSize", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSize\"}}]")]
        public virtual void PutSize(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize)}, new object[]{@value});
        }

        [JsiiMethod(name: "putSource", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSource\"}}]")]
        public virtual void PutSource(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource)}, new object[]{@value});
        }

        [JsiiMethod(name: "putTimeouts", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointTimeouts\"}}]")]
        public virtual void PutTimeouts(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointTimeouts @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointTimeouts)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetId")]
        public virtual void ResetId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetMicrovmId")]
        public virtual void ResetMicrovmId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetName")]
        public virtual void ResetName()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRegion")]
        public virtual void ResetRegion()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSize")]
        public virtual void ResetSize()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSource")]
        public virtual void ResetSource()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeouts")]
        public virtual void ResetTimeouts()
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
        = GetStaticProperty<string>(typeof(digitalocean.MicrovmCheckpoint.MicrovmCheckpoint))!;

        [JsiiProperty(name: "createdAt", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CreatedAt
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "diskBytes", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double DiskBytes
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiProperty(name: "failureReason", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string FailureReason
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "memoryBytes", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double MemoryBytes
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiProperty(name: "microvmName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MicrovmName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OciRef
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "size", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSizeOutputReference\"}")]
        public virtual digitalocean.MicrovmCheckpoint.MicrovmCheckpointSizeOutputReference Size
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.MicrovmCheckpointSizeOutputReference>()!;
        }

        [JsiiProperty(name: "source", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceOutputReference\"}")]
        public virtual digitalocean.MicrovmCheckpoint.MicrovmCheckpointSourceOutputReference Source
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.MicrovmCheckpointSourceOutputReference>()!;
        }

        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Status
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointTimeoutsOutputReference\"}")]
        public virtual digitalocean.MicrovmCheckpoint.MicrovmCheckpointTimeoutsOutputReference Timeouts
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.MicrovmCheckpointTimeoutsOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "idInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? IdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "microvmIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? MicrovmIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "nameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? NameInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "regionInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RegionInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "sizeInput", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSize\"}", isOptional: true)]
        public virtual digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize? SizeInput
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "sourceInput", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSource\"}", isOptional: true)]
        public virtual digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource? SourceInput
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="digitalocean.MicrovmCheckpoint.IMicrovmCheckpointTimeouts" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeoutsInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointTimeouts\"}]}}", isOptional: true)]
        public virtual object? TimeoutsInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "microvmId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MicrovmId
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

        [JsiiProperty(name: "region", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Region
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
