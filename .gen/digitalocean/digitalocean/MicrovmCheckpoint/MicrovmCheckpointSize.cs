using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "digitalocean.microvmCheckpoint.MicrovmCheckpointSize")]
    public class MicrovmCheckpointSize : digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize
    {
        /// <summary>Number of vCPUs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#cpu MicrovmCheckpoint#cpu}
        /// </remarks>
        [JsiiProperty(name: "cpu", typeJson: "{\"primitive\":\"number\"}")]
        public double Cpu
        {
            get;
            set;
        }

        /// <summary>Memory in MiB.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/microvm_checkpoint#memory MicrovmCheckpoint#memory}
        /// </remarks>
        [JsiiProperty(name: "memory", typeJson: "{\"primitive\":\"number\"}")]
        public double Memory
        {
            get;
            set;
        }
    }
}
