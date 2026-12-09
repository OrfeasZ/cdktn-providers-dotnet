using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.InsightsLogExportDestination
{
    [JsiiInterface(nativeType: typeof(IInsightsLogExportDestinationHeader), fullyQualifiedName: "digitalocean.insightsLogExportDestination.InsightsLogExportDestinationHeader")]
    public interface IInsightsLogExportDestinationHeader
    {
        /// <summary>The header name, such as Authorization or X-Scope-OrgID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#name InsightsLogExportDestination#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>When true, the value is a credential and is never returned by the API.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#secret InsightsLogExportDestination#secret}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "secret", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Secret
        {
            get
            {
                return null;
            }
        }

        /// <summary>The header value.</summary>
        /// <remarks>
        /// Required on create for secret headers. On update, omit or leave empty for an existing secret to keep the stored credential.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#value InsightsLogExportDestination#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Value
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IInsightsLogExportDestinationHeader), fullyQualifiedName: "digitalocean.insightsLogExportDestination.InsightsLogExportDestinationHeader")]
        internal sealed class _Proxy : DeputyBase, digitalocean.InsightsLogExportDestination.IInsightsLogExportDestinationHeader
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The header name, such as Authorization or X-Scope-OrgID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#name InsightsLogExportDestination#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>When true, the value is a credential and is never returned by the API.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#secret InsightsLogExportDestination#secret}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "secret", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Secret
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The header value.</summary>
            /// <remarks>
            /// Required on create for secret headers. On update, omit or leave empty for an existing secret to keep the stored credential.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/digitalocean/digitalocean/2.111.0/docs/resources/insights_log_export_destination#value InsightsLogExportDestination#value}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Value
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
