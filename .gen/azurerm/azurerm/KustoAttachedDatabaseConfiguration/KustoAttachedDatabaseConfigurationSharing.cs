using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KustoAttachedDatabaseConfiguration
{
    [JsiiByValue(fqn: "azurerm.kustoAttachedDatabaseConfiguration.KustoAttachedDatabaseConfigurationSharing")]
    public class KustoAttachedDatabaseConfigurationSharing : azurerm.KustoAttachedDatabaseConfiguration.IKustoAttachedDatabaseConfigurationSharing
    {
        /// <summary>List of external tables exclude from the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#external_tables_to_exclude KustoAttachedDatabaseConfiguration#external_tables_to_exclude}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "externalTablesToExclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ExternalTablesToExclude
        {
            get;
            set;
        }

        /// <summary>List of external tables to include in the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#external_tables_to_include KustoAttachedDatabaseConfiguration#external_tables_to_include}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "externalTablesToInclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ExternalTablesToInclude
        {
            get;
            set;
        }

        /// <summary>List of functions to exclude from the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#functions_to_exclude KustoAttachedDatabaseConfiguration#functions_to_exclude}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "functionsToExclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? FunctionsToExclude
        {
            get;
            set;
        }

        /// <summary>List of functions to include in the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#functions_to_include KustoAttachedDatabaseConfiguration#functions_to_include}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "functionsToInclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? FunctionsToInclude
        {
            get;
            set;
        }

        /// <summary>List of materialized views exclude from the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#materialized_views_to_exclude KustoAttachedDatabaseConfiguration#materialized_views_to_exclude}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "materializedViewsToExclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? MaterializedViewsToExclude
        {
            get;
            set;
        }

        /// <summary>List of materialized views to include in the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#materialized_views_to_include KustoAttachedDatabaseConfiguration#materialized_views_to_include}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "materializedViewsToInclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? MaterializedViewsToInclude
        {
            get;
            set;
        }

        /// <summary>List of tables to exclude from the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#tables_to_exclude KustoAttachedDatabaseConfiguration#tables_to_exclude}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tablesToExclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? TablesToExclude
        {
            get;
            set;
        }

        /// <summary>List of tables to include in the follower database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kusto_attached_database_configuration#tables_to_include KustoAttachedDatabaseConfiguration#tables_to_include}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tablesToInclude", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? TablesToInclude
        {
            get;
            set;
        }
    }
}
