using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbGremlinGraph
{
    [JsiiInterface(nativeType: typeof(ICosmosdbGremlinGraphUniqueKey), fullyQualifiedName: "azurerm.cosmosdbGremlinGraph.CosmosdbGremlinGraphUniqueKey")]
    public interface ICosmosdbGremlinGraphUniqueKey
    {
        /// <summary>A list of paths to use for this unique key.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_gremlin_graph#paths CosmosdbGremlinGraph#paths}
        /// </remarks>
        [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Paths
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbGremlinGraphUniqueKey), fullyQualifiedName: "azurerm.cosmosdbGremlinGraph.CosmosdbGremlinGraphUniqueKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbGremlinGraph.ICosmosdbGremlinGraphUniqueKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of paths to use for this unique key.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_gremlin_graph#paths CosmosdbGremlinGraph#paths}
            /// </remarks>
            [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Paths
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
