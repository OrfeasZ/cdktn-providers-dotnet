using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseSqlPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.synapseSqlPool.SynapseSqlPoolRestore")]
    public class SynapseSqlPoolRestore : azurerm.SynapseSqlPool.ISynapseSqlPoolRestore
    {
        /// <summary>The Snapshot time to restore formatted as an RFC3339 date string.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_sql_pool#point_in_time SynapseSqlPool#point_in_time}
        /// </remarks>
        [JsiiProperty(name: "pointInTime", typeJson: "{\"primitive\":\"string\"}")]
        public string PointInTime
        {
            get;
            set;
        }

        /// <summary>The ID of the Synapse SQL Pool or SQL Database which is to restore.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_sql_pool#source_database_id SynapseSqlPool#source_database_id}
        /// </remarks>
        [JsiiProperty(name: "sourceDatabaseId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceDatabaseId
        {
            get;
            set;
        }
    }
}
