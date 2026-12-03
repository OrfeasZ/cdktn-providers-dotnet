using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MongoCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mongoCluster.MongoClusterRestore")]
    public class MongoClusterRestore : azurerm.MongoCluster.IMongoClusterRestore
    {
        /// <summary>The point in time (in UTC) to restore from, in ISO 8601 format (e.g., `2024-01-01T00:00:00Z`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mongo_cluster#point_in_time_utc MongoCluster#point_in_time_utc}
        /// </remarks>
        [JsiiProperty(name: "pointInTimeUtc", typeJson: "{\"primitive\":\"string\"}")]
        public string PointInTimeUtc
        {
            get;
            set;
        }

        /// <summary>The ID of the source MongoDB Cluster to restore from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mongo_cluster#source_id MongoCluster#source_id}
        /// </remarks>
        [JsiiProperty(name: "sourceId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceId
        {
            get;
            set;
        }
    }
}
