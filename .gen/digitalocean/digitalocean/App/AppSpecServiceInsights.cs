using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiByValue(fqn: "digitalocean.app.AppSpecServiceInsights")]
    public class AppSpecServiceInsights : digitalocean.App.IAppSpecServiceInsights
    {
        /// <summary>logs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecServiceInsightsLogs\"}", isOptional: true)]
        public digitalocean.App.IAppSpecServiceInsightsLogs? Logs
        {
            get;
            set;
        }
    }
}
