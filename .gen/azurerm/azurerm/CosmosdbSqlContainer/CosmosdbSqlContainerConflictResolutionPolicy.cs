using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbSqlContainer
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cosmosdbSqlContainer.CosmosdbSqlContainerConflictResolutionPolicy")]
    public class CosmosdbSqlContainerConflictResolutionPolicy : azurerm.CosmosdbSqlContainer.ICosmosdbSqlContainerConflictResolutionPolicy
    {
        /// <summary>The conflict resolution mode.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#mode CosmosdbSqlContainer#mode}
        /// </remarks>
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
        public string Mode
        {
            get;
            set;
        }

        /// <summary>The conflict resolution path in the case of `LastWriterWins` mode.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#conflict_resolution_path CosmosdbSqlContainer#conflict_resolution_path}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "conflictResolutionPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ConflictResolutionPath
        {
            get;
            set;
        }

        /// <summary>The procedure to resolve conflicts in the case of `Custom` mode.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#conflict_resolution_procedure CosmosdbSqlContainer#conflict_resolution_procedure}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "conflictResolutionProcedure", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ConflictResolutionProcedure
        {
            get;
            set;
        }
    }
}
