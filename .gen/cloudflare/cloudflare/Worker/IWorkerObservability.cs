using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.Worker
{
    [JsiiInterface(nativeType: typeof(IWorkerObservability), fullyQualifiedName: "cloudflare.worker.WorkerObservability")]
    public interface IWorkerObservability
    {
        /// <summary>Agents observability settings for the Worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#agents Worker#agents}
        /// </remarks>
        [JsiiProperty(name: "agents", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityAgents\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.Worker.IWorkerObservabilityAgents? Agents
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether observability is enabled for the Worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#enabled Worker#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Enabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The sampling rate for observability. From 0 to 1 (1 = 100%, 0.1 = 10%).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#head_sampling_rate Worker#head_sampling_rate}
        /// </remarks>
        [JsiiProperty(name: "headSamplingRate", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? HeadSamplingRate
        {
            get
            {
                return null;
            }
        }

        /// <summary>Real-time Issues settings for the Worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#issues Worker#issues}
        /// </remarks>
        [JsiiProperty(name: "issues", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityIssues\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.Worker.IWorkerObservabilityIssues? Issues
        {
            get
            {
                return null;
            }
        }

        /// <summary>Log settings for the Worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#logs Worker#logs}
        /// </remarks>
        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityLogs\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.Worker.IWorkerObservabilityLogs? Logs
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether query strings are removed from request URLs in logs and traces.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#redact_query_string Worker#redact_query_string}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "redactQueryString", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? RedactQueryString
        {
            get
            {
                return null;
            }
        }

        /// <summary>Trace settings for the Worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#traces Worker#traces}
        /// </remarks>
        [JsiiProperty(name: "traces", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityTraces\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.Worker.IWorkerObservabilityTraces? Traces
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IWorkerObservability), fullyQualifiedName: "cloudflare.worker.WorkerObservability")]
        internal sealed class _Proxy : DeputyBase, cloudflare.Worker.IWorkerObservability
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Agents observability settings for the Worker.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#agents Worker#agents}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "agents", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityAgents\"}", isOptional: true)]
            public cloudflare.Worker.IWorkerObservabilityAgents? Agents
            {
                get => GetInstanceProperty<cloudflare.Worker.IWorkerObservabilityAgents?>();
            }

            /// <summary>Whether observability is enabled for the Worker.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#enabled Worker#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Enabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The sampling rate for observability. From 0 to 1 (1 = 100%, 0.1 = 10%).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#head_sampling_rate Worker#head_sampling_rate}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "headSamplingRate", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? HeadSamplingRate
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Real-time Issues settings for the Worker.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#issues Worker#issues}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "issues", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityIssues\"}", isOptional: true)]
            public cloudflare.Worker.IWorkerObservabilityIssues? Issues
            {
                get => GetInstanceProperty<cloudflare.Worker.IWorkerObservabilityIssues?>();
            }

            /// <summary>Log settings for the Worker.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#logs Worker#logs}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityLogs\"}", isOptional: true)]
            public cloudflare.Worker.IWorkerObservabilityLogs? Logs
            {
                get => GetInstanceProperty<cloudflare.Worker.IWorkerObservabilityLogs?>();
            }

            /// <summary>Whether query strings are removed from request URLs in logs and traces.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#redact_query_string Worker#redact_query_string}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "redactQueryString", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? RedactQueryString
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Trace settings for the Worker.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker#traces Worker#traces}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "traces", typeJson: "{\"fqn\":\"cloudflare.worker.WorkerObservabilityTraces\"}", isOptional: true)]
            public cloudflare.Worker.IWorkerObservabilityTraces? Traces
            {
                get => GetInstanceProperty<cloudflare.Worker.IWorkerObservabilityTraces?>();
            }
        }
    }
}
