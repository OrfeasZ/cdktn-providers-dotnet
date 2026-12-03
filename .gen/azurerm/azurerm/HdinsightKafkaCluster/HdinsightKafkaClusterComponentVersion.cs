using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightKafkaCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.hdinsightKafkaCluster.HdinsightKafkaClusterComponentVersion")]
    public class HdinsightKafkaClusterComponentVersion : azurerm.HdinsightKafkaCluster.IHdinsightKafkaClusterComponentVersion
    {
        /// <summary>The version of Kafka which should be used for this HDInsight Kafka Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_kafka_cluster#kafka HdinsightKafkaCluster#kafka}
        /// </remarks>
        [JsiiProperty(name: "kafka", typeJson: "{\"primitive\":\"string\"}")]
        public string Kafka
        {
            get;
            set;
        }
    }
}
