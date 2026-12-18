using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    [JsiiInterface(nativeType: typeof(IMicrovmCheckpointSource), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSource")]
    public interface IMicrovmCheckpointSource
    {
        /// <summary>OCI reference of the container image.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#oci_ref MicrovmCheckpoint#oci_ref}
        /// </remarks>
        [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
        string OciRef
        {
            get;
        }

        /// <summary>registry_credential block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#registry_credential MicrovmCheckpoint#registry_credential}
        /// </remarks>
        [JsiiProperty(name: "registryCredential", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential? RegistryCredential
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMicrovmCheckpointSource), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSource")]
        internal sealed class _Proxy : DeputyBase, digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>OCI reference of the container image.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#oci_ref MicrovmCheckpoint#oci_ref}
            /// </remarks>
            [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
            public string OciRef
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>registry_credential block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#registry_credential MicrovmCheckpoint#registry_credential}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "registryCredential", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential\"}", isOptional: true)]
            public digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential? RegistryCredential
            {
                get => GetInstanceProperty<digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential?>();
            }
        }
    }
}
