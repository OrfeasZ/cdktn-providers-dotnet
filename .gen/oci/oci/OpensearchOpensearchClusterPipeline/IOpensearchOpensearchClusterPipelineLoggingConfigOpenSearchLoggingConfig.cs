using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchClusterPipeline
{
    [JsiiInterface(nativeType: typeof(IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig")]
    public interface IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#log_retention_days OpensearchOpensearchClusterPipeline#log_retention_days}.</summary>
        [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
        double LogRetentionDays
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig")]
        internal sealed class _Proxy : DeputyBase, oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#log_retention_days OpensearchOpensearchClusterPipeline#log_retention_days}.</summary>
            [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
            public double LogRetentionDays
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
