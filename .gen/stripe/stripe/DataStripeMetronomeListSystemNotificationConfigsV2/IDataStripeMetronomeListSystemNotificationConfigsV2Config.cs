using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.DataStripeMetronomeListSystemNotificationConfigsV2
{
    [JsiiInterface(nativeType: typeof(IDataStripeMetronomeListSystemNotificationConfigsV2Config), fullyQualifiedName: "stripe.dataStripeMetronomeListSystemNotificationConfigsV2.DataStripeMetronomeListSystemNotificationConfigsV2Config")]
    public interface IDataStripeMetronomeListSystemNotificationConfigsV2Config : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Values for named path parameters, such as customer_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#path_params DataStripeMetronomeListSystemNotificationConfigsV2#path_params}
        /// </remarks>
        [JsiiProperty(name: "pathParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? PathParams
        {
            get
            {
                return null;
            }
        }

        /// <summary>URL query parameters.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#query_params DataStripeMetronomeListSystemNotificationConfigsV2#query_params}
        /// </remarks>
        [JsiiProperty(name: "queryParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? QueryParams
        {
            get
            {
                return null;
            }
        }

        /// <summary>HCL object using Metronome OpenAPI field names. Prefer this over request_json.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#request DataStripeMetronomeListSystemNotificationConfigsV2#request}
        /// </remarks>
        [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, object>? Request
        {
            get
            {
                return null;
            }
        }

        /// <summary>JSON request body using the Metronome OpenAPI field names.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#request_json DataStripeMetronomeListSystemNotificationConfigsV2#request_json}
        /// </remarks>
        [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RequestJson
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataStripeMetronomeListSystemNotificationConfigsV2Config), fullyQualifiedName: "stripe.dataStripeMetronomeListSystemNotificationConfigsV2.DataStripeMetronomeListSystemNotificationConfigsV2Config")]
        internal sealed class _Proxy : DeputyBase, stripe.DataStripeMetronomeListSystemNotificationConfigsV2.IDataStripeMetronomeListSystemNotificationConfigsV2Config
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Values for named path parameters, such as customer_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#path_params DataStripeMetronomeListSystemNotificationConfigsV2#path_params}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "pathParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? PathParams
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>URL query parameters.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#query_params DataStripeMetronomeListSystemNotificationConfigsV2#query_params}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "queryParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? QueryParams
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>HCL object using Metronome OpenAPI field names. Prefer this over request_json.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#request DataStripeMetronomeListSystemNotificationConfigsV2#request}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, object>? Request
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>?>();
            }

            /// <summary>JSON request body using the Metronome OpenAPI field names.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_list_system_notification_configs_v2#request_json DataStripeMetronomeListSystemNotificationConfigsV2#request_json}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RequestJson
            {
                get => GetInstanceProperty<string?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
