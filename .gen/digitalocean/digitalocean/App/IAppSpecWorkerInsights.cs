using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiInterface(nativeType: typeof(IAppSpecWorkerInsights), fullyQualifiedName: "digitalocean.app.AppSpecWorkerInsights")]
    public interface IAppSpecWorkerInsights
    {
        /// <summary>logs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
        /// </remarks>
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecWorkerInsightsLogs\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        digitalocean.App.IAppSpecWorkerInsightsLogs? Logs
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAppSpecWorkerInsights), fullyQualifiedName: "digitalocean.app.AppSpecWorkerInsights")]
        internal sealed class _Proxy : DeputyBase, digitalocean.App.IAppSpecWorkerInsights
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>logs block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecWorkerInsightsLogs\"}", isOptional: true)]
            public digitalocean.App.IAppSpecWorkerInsightsLogs? Logs
            {
                get => GetInstanceProperty<digitalocean.App.IAppSpecWorkerInsightsLogs?>();
            }
        }
    }
}
