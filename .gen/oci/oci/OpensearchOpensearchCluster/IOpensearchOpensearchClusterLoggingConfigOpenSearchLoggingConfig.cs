using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchCluster
{
    [JsiiInterface(nativeType: typeof(IOpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchCluster.OpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig")]
    public interface IOpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster#log_retention_days OpensearchOpensearchCluster#log_retention_days}.</summary>
        [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
        double LogRetentionDays
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IOpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig), fullyQualifiedName: "oci.opensearchOpensearchCluster.OpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig")]
        internal sealed class _Proxy : DeputyBase, oci.OpensearchOpensearchCluster.IOpensearchOpensearchClusterLoggingConfigOpenSearchLoggingConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/opensearch_opensearch_cluster#log_retention_days OpensearchOpensearchCluster#log_retention_days}.</summary>
            [JsiiProperty(name: "logRetentionDays", typeJson: "{\"primitive\":\"number\"}")]
            public double LogRetentionDays
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
