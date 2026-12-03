using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbSqlContainer
{
    [JsiiInterface(nativeType: typeof(ICosmosdbSqlContainerUniqueKey), fullyQualifiedName: "azurerm.cosmosdbSqlContainer.CosmosdbSqlContainerUniqueKey")]
    public interface ICosmosdbSqlContainerUniqueKey
    {
        /// <summary>A list of paths to use for this unique key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#paths CosmosdbSqlContainer#paths}
        /// </remarks>
        [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Paths
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbSqlContainerUniqueKey), fullyQualifiedName: "azurerm.cosmosdbSqlContainer.CosmosdbSqlContainerUniqueKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbSqlContainer.ICosmosdbSqlContainerUniqueKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of paths to use for this unique key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#paths CosmosdbSqlContainer#paths}
            /// </remarks>
            [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Paths
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
