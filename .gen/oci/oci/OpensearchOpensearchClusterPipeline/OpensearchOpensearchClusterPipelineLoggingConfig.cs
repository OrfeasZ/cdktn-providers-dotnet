using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchClusterPipeline
{
    [JsiiByValue(fqn: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfig")]
    public class OpensearchOpensearchClusterPipelineLoggingConfig : oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfig
    {
        private object? _openSearchLoggingConfig;

        /// <summary>open_search_logging_config block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#open_search_logging_config OpensearchOpensearchClusterPipeline#open_search_logging_config}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "openSearchLoggingConfig", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? OpenSearchLoggingConfig
        {
            get => _openSearchLoggingConfig;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _openSearchLoggingConfig = value;
            }
        }
    }
}
