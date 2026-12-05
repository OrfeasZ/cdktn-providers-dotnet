using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.WorkersScript
{
    [JsiiByValue(fqn: "cloudflare.workersScript.WorkersScriptBindingsOutbound")]
    public class WorkersScriptBindingsOutbound : cloudflare.WorkersScript.IWorkersScriptBindingsOutbound
    {
        private object? _params;

        /// <summary>Pass information from the Dispatch Worker to the Outbound Worker through the parameters.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/workers_script#params WorkersScript#params}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkersScript.IWorkersScriptBindingsOutboundParams" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "params", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workersScript.WorkersScriptBindingsOutboundParams\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Params
        {
            get => _params;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case cloudflare.WorkersScript.IWorkersScriptBindingsOutboundParams[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(cloudflare.WorkersScript.IWorkersScriptBindingsOutboundParams).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _params = value;
            }
        }

        /// <summary>Outbound worker.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/workers_script#worker WorkersScript#worker}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "worker", typeJson: "{\"fqn\":\"cloudflare.workersScript.WorkersScriptBindingsOutboundWorker\"}", isOptional: true)]
        public cloudflare.WorkersScript.IWorkersScriptBindingsOutboundWorker? Worker
        {
            get;
            set;
        }
    }
}
