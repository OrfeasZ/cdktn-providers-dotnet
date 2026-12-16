using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchClusterPipeline
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig")]
    public class OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig : oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster_pipeline#log_retention_days OpensearchOpensearchClusterPipeline#log_retention_days}.</summary>
        [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
        public double LogRetentionDays
        {
            get;
            set;
        }
    }
}
