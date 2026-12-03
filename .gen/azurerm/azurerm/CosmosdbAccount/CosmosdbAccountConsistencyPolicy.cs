using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cosmosdbAccount.CosmosdbAccountConsistencyPolicy")]
    public class CosmosdbAccountConsistencyPolicy : azurerm.CosmosdbAccount.ICosmosdbAccountConsistencyPolicy
    {
        /// <summary>The Consistency Level to use for this CosmosDB Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#consistency_level CosmosdbAccount#consistency_level}
        /// </remarks>
        [JsiiProperty(name: "consistencyLevel", typeJson: "{\"primitive\":\"string\"}")]
        public string ConsistencyLevel
        {
            get;
            set;
        }

        /// <summary>When used with the Bounded Staleness consistency level, this value represents the time amount of staleness (in seconds) tolerated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#max_interval_in_seconds CosmosdbAccount#max_interval_in_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxIntervalInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxIntervalInSeconds
        {
            get;
            set;
        }

        /// <summary>When used with the Bounded Staleness consistency level, this value represents the number of stale requests tolerated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#max_staleness_prefix CosmosdbAccount#max_staleness_prefix}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxStalenessPrefix", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxStalenessPrefix
        {
            get;
            set;
        }
    }
}
