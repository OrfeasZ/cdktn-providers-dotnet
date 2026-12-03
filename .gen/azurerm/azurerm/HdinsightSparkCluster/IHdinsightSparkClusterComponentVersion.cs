using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightSparkCluster
{
    [JsiiInterface(nativeType: typeof(IHdinsightSparkClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightSparkCluster.HdinsightSparkClusterComponentVersion")]
    public interface IHdinsightSparkClusterComponentVersion
    {
        /// <summary>The version of Spark which should be used for this HDInsight Spark Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#spark HdinsightSparkCluster#spark}
        /// </remarks>
        [JsiiProperty(name: "spark", typeJson: "{\"primitive\":\"string\"}")]
        string Spark
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IHdinsightSparkClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightSparkCluster.HdinsightSparkClusterComponentVersion")]
        internal sealed class _Proxy : DeputyBase, azurerm.HdinsightSparkCluster.IHdinsightSparkClusterComponentVersion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The version of Spark which should be used for this HDInsight Spark Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#spark HdinsightSparkCluster#spark}
            /// </remarks>
            [JsiiProperty(name: "spark", typeJson: "{\"primitive\":\"string\"}")]
            public string Spark
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
