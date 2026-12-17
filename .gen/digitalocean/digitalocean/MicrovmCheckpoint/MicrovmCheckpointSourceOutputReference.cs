using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    [JsiiClass(nativeType: typeof(digitalocean.MicrovmCheckpoint.MicrovmCheckpointSourceOutputReference), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSourceOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MicrovmCheckpointSourceOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MicrovmCheckpointSourceOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MicrovmCheckpointSourceOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MicrovmCheckpointSourceOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putRegistryCredential", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential\"}}]")]
        public virtual void PutRegistryCredential(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetRegistryCredential")]
        public virtual void ResetRegistryCredential()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "registryCredential", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredentialOutputReference\"}")]
        public virtual digitalocean.MicrovmCheckpoint.MicrovmCheckpointSourceRegistryCredentialOutputReference RegistryCredential
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.MicrovmCheckpointSourceRegistryCredentialOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "ociRefInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? OciRefInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "registryCredentialInput", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential\"}", isOptional: true)]
        public virtual digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential? RegistryCredentialInput
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential?>();
        }

        [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OciRef
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSource\"}", isOptional: true)]
        public virtual digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource? InternalValue
        {
            get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource?>();
            set => SetInstanceProperty(value);
        }
    }
}
