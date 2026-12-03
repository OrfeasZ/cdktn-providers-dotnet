using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightHbaseCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.hdinsightHbaseCluster.HdinsightHbaseClusterComponentVersion")]
    public class HdinsightHbaseClusterComponentVersion : azurerm.HdinsightHbaseCluster.IHdinsightHbaseClusterComponentVersion
    {
        /// <summary>The version of HBase which should be used for this HDInsight HBase Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_hbase_cluster#hbase HdinsightHbaseCluster#hbase}
        /// </remarks>
        [JsiiProperty(name: "hbase", typeJson: "{\"primitive\":\"string\"}")]
        public string Hbase
        {
            get;
            set;
        }
    }
}
