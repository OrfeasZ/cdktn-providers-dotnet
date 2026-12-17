using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.MicrovmCheckpoint
{
    [JsiiInterface(nativeType: typeof(IMicrovmCheckpointSize), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSize")]
    public interface IMicrovmCheckpointSize
    {
        /// <summary>Number of vCPUs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint#cpu MicrovmCheckpoint#cpu}
        /// </remarks>
        [JsiiProperty(name: "cpu", typeJson: "{\"primitive\":\"number\"}")]
        double Cpu
        {
            get;
        }

        /// <summary>Memory in MiB.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint#memory MicrovmCheckpoint#memory}
        /// </remarks>
        [JsiiProperty(name: "memory", typeJson: "{\"primitive\":\"number\"}")]
        double Memory
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMicrovmCheckpointSize), fullyQualifiedName: "digitalocean.microvmCheckpoint.MicrovmCheckpointSize")]
        internal sealed class _Proxy : DeputyBase, digitalocean.MicrovmCheckpoint.IMicrovmCheckpointSize
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Number of vCPUs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint#cpu MicrovmCheckpoint#cpu}
            /// </remarks>
            [JsiiProperty(name: "cpu", typeJson: "{\"primitive\":\"number\"}")]
            public double Cpu
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Memory in MiB.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.112.0/docs/resources/microvm_checkpoint#memory MicrovmCheckpoint#memory}
            /// </remarks>
            [JsiiProperty(name: "memory", typeJson: "{\"primitive\":\"number\"}")]
            public double Memory
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
