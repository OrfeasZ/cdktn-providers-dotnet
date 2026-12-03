using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightKafkaCluster
{
    [JsiiInterface(nativeType: typeof(IHdinsightKafkaClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightKafkaCluster.HdinsightKafkaClusterComponentVersion")]
    public interface IHdinsightKafkaClusterComponentVersion
    {
        /// <summary>The version of Kafka which should be used for this HDInsight Kafka Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_kafka_cluster#kafka HdinsightKafkaCluster#kafka}
        /// </remarks>
        [JsiiProperty(name: "kafka", typeJson: "{\"primitive\":\"string\"}")]
        string Kafka
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IHdinsightKafkaClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightKafkaCluster.HdinsightKafkaClusterComponentVersion")]
        internal sealed class _Proxy : DeputyBase, azurerm.HdinsightKafkaCluster.IHdinsightKafkaClusterComponentVersion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The version of Kafka which should be used for this HDInsight Kafka Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_kafka_cluster#kafka HdinsightKafkaCluster#kafka}
            /// </remarks>
            [JsiiProperty(name: "kafka", typeJson: "{\"primitive\":\"string\"}")]
            public string Kafka
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
