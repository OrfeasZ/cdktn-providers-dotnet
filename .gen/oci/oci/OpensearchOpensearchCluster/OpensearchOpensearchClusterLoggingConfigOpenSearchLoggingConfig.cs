using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "oci.opensearchOpensearchCluster.OpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig")]
    public class OpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig : oci.OpensearchOpensearchCluster.IOpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster#log_retention_days OpensearchOpensearchCluster#log_retention_days}.</summary>
        [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
        public double LogRetentionDays
        {
            get;
            set;
        }
    }
}
