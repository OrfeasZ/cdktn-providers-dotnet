using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "digitalocean.microvmCheckpoint.MicrovmCheckpointSource")]
    public class MicrovmCheckpointSource : digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSource
    {
        /// <summary>OCI reference of the container image.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#oci_ref MicrovmCheckpoint#oci_ref}
        /// </remarks>
        [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
        public string OciRef
        {
            get;
            set;
        }

        /// <summary>registry_credential block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#registry_credential MicrovmCheckpoint#registry_credential}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "registryCredential", typeJson: "{\"fqn\":\"digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential\"}", isOptional: true)]
        public digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential? RegistryCredential
        {
            get;
            set;
        }
    }
}
