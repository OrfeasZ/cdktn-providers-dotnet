using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "digitalocean.microvmCheckpoint.MicrovmCheckpointSourceRegistryCredential")]
    public class MicrovmCheckpointSourceRegistryCredential : digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSourceRegistryCredential
    {
        /// <summary>Registry password or token. Write-only: never stored in state. Requires Terraform 1.11 or later.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.1/docs/resources/microvm_checkpoint#password_wo MicrovmCheckpoint#password_wo}
        /// </remarks>
        [JsiiProperty(name: "passwordWo", typeJson: "{\"primitive\":\"string\"}")]
        public string PasswordWo
        {
            get;
            set;
        }

        /// <summary>Registry user name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.1/docs/resources/microvm_checkpoint#username MicrovmCheckpoint#username}
        /// </remarks>
        [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}")]
        public string Username
        {
            get;
            set;
        }
    }
}
