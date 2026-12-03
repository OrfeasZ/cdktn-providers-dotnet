using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PostgresqlFlexibleServer
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.postgresqlFlexibleServer.PostgresqlFlexibleServerCluster")]
    public class PostgresqlFlexibleServerCluster : azurerm.PostgresqlFlexibleServer.IPostgresqlFlexibleServerCluster
    {
        /// <summary>The number of nodes in the cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/postgresql_flexible_server#size PostgresqlFlexibleServer#size}
        /// </remarks>
        [JsiiProperty(name: "size", typeJson: "{\"primitive\":\"number\"}")]
        public double Size
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/postgresql_flexible_server#default_database_name PostgresqlFlexibleServer#default_database_name}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "defaultDatabaseName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DefaultDatabaseName
        {
            get;
            set;
        }
    }
}
