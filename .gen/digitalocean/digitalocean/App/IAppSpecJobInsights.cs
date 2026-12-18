using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiInterface(nativeType: typeof(IAppSpecJobInsights), fullyQualifiedName: "digitalocean.app.AppSpecJobInsights")]
    public interface IAppSpecJobInsights
    {
        /// <summary>logs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
        /// </remarks>
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecJobInsightsLogs\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        digitalocean.App.IAppSpecJobInsightsLogs? Logs
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAppSpecJobInsights), fullyQualifiedName: "digitalocean.app.AppSpecJobInsights")]
        internal sealed class _Proxy : DeputyBase, digitalocean.App.IAppSpecJobInsights
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>logs block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecJobInsightsLogs\"}", isOptional: true)]
            public digitalocean.App.IAppSpecJobInsightsLogs? Logs
            {
                get => GetInstanceProperty<digitalocean.App.IAppSpecJobInsightsLogs?>();
            }
        }
    }
}
