using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiInterface(nativeType: typeof(IAppSpecServiceInsights), fullyQualifiedName: "digitalocean.app.AppSpecServiceInsights")]
    public interface IAppSpecServiceInsights
    {
        /// <summary>logs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
        /// </remarks>
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecServiceInsightsLogs\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        digitalocean.App.IAppSpecServiceInsightsLogs? Logs
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAppSpecServiceInsights), fullyQualifiedName: "digitalocean.app.AppSpecServiceInsights")]
        internal sealed class _Proxy : DeputyBase, digitalocean.App.IAppSpecServiceInsights
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>logs block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecServiceInsightsLogs\"}", isOptional: true)]
            public digitalocean.App.IAppSpecServiceInsightsLogs? Logs
            {
                get => GetInstanceProperty<digitalocean.App.IAppSpecServiceInsightsLogs?>();
            }
        }
    }
}
