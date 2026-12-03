using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.cosmosdbAccount.CosmosdbAccountRestore")]
    public class CosmosdbAccountRestore : azurerm.CosmosdbAccount.ICosmosdbAccountRestore
    {
        /// <summary>The creation time of the database or the collection (Datetime Format `RFC 3339`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#restore_timestamp_in_utc CosmosdbAccount#restore_timestamp_in_utc}
        /// </remarks>
        [JsiiProperty(name: "restoreTimestampInUtc", typeJson: "{\"primitive\":\"string\"}")]
        public string RestoreTimestampInUtc
        {
            get;
            set;
        }

        /// <summary>The resource ID of the restorable database account from which the restore has to be initiated.</summary>
        /// <remarks>
        /// The example is <c>/subscriptions/{subscriptionId}/providers/Microsoft.DocumentDB/locations/{location}/restorableDatabaseAccounts/{restorableDatabaseAccountName}</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#source_cosmosdb_account_id CosmosdbAccount#source_cosmosdb_account_id}
        /// </remarks>
        [JsiiProperty(name: "sourceCosmosdbAccountId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceCosmosdbAccountId
        {
            get;
            set;
        }

        private object? _database;

        /// <summary>database block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#database CosmosdbAccount#database}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.CosmosdbAccount.ICosmosdbAccountRestoreDatabase" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "database", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.cosmosdbAccount.CosmosdbAccountRestoreDatabase\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Database
        {
            get => _database;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.CosmosdbAccount.ICosmosdbAccountRestoreDatabase[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.CosmosdbAccount.ICosmosdbAccountRestoreDatabase).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _database = value;
            }
        }

        private object? _gremlinDatabase;

        /// <summary>gremlin_database block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#gremlin_database CosmosdbAccount#gremlin_database}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.CosmosdbAccount.ICosmosdbAccountRestoreGremlinDatabase" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "gremlinDatabase", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.cosmosdbAccount.CosmosdbAccountRestoreGremlinDatabase\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? GremlinDatabase
        {
            get => _gremlinDatabase;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.CosmosdbAccount.ICosmosdbAccountRestoreGremlinDatabase[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.CosmosdbAccount.ICosmosdbAccountRestoreGremlinDatabase).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _gremlinDatabase = value;
            }
        }

        /// <summary>A list of specific tables available for restore.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#tables_to_restore CosmosdbAccount#tables_to_restore}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tablesToRestore", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? TablesToRestore
        {
            get;
            set;
        }
    }
}
