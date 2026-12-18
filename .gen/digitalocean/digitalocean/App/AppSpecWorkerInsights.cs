using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiByValue(fqn: "digitalocean.app.AppSpecWorkerInsights")]
    public class AppSpecWorkerInsights : digitalocean.App.IAppSpecWorkerInsights
    {
        /// <summary>logs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.113.0/docs/resources/app#logs App#logs}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecWorkerInsightsLogs\"}", isOptional: true)]
        public digitalocean.App.IAppSpecWorkerInsightsLogs? Logs
        {
            get;
            set;
        }
    }
}
