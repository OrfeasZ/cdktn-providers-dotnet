using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    [JsiiInterface(nativeType: typeof(IMicrovmCheckpointSourceRegistryCredential), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential")]
    public interface IMicrovmCheckpointSourceRegistryCredential
    {
        /// <summary>Registry password or token. Write-only: never stored in state. Requires Terraform 1.11 or later.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#password_wo MicrovmCheckpoint#password_wo}
        /// </remarks>
        [JsiiProperty(name: "passwordWo", typeJson: "{\"primitive\":\"string\"}")]
        string PasswordWo
        {
            get;
        }

        /// <summary>Registry user name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#username MicrovmCheckpoint#username}
        /// </remarks>
        [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}")]
        string Username
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMicrovmCheckpointSourceRegistryCredential), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential")]
        internal sealed class _Proxy : DeputyBase, digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Registry password or token. Write-only: never stored in state. Requires Terraform 1.11 or later.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#password_wo MicrovmCheckpoint#password_wo}
            /// </remarks>
            [JsiiProperty(name: "passwordWo", typeJson: "{\"primitive\":\"string\"}")]
            public string PasswordWo
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Registry user name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#username MicrovmCheckpoint#username}
            /// </remarks>
            [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}")]
            public string Username
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
