using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchClusterPipeline
{
    [JsiiInterface(nativeType: typeof(IOpensearchOpensearchClusterPipelineLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfig")]
    public interface IOpensearchOpensearchClusterPipelineLoggingConfig
    {
        /// <summary>open_search_logging_config block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#open_search_logging_config OpensearchOpensearchClusterPipeline#open_search_logging_config}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "openSearchLoggingConfig", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? OpenSearchLoggingConfig
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IOpensearchOpensearchClusterPipelineLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfig")]
        internal sealed class _Proxy : DeputyBase, oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>open_search_logging_config block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#open_search_logging_config OpensearchOpensearchClusterPipeline#open_search_logging_config}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "openSearchLoggingConfig", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? OpenSearchLoggingConfig
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
