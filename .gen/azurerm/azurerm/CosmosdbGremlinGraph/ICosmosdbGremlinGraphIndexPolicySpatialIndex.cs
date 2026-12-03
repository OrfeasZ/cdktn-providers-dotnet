using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbGremlinGraph
{
    [JsiiInterface(nativeType: typeof(ICosmosdbGremlinGraphIndexPolicySpatialIndex), fullyQualifiedName: "azurerm.cosmosdbGremlinGraph.CosmosdbGremlinGraphIndexPolicySpatialIndex")]
    public interface ICosmosdbGremlinGraphIndexPolicySpatialIndex
    {
        /// <summary>Path for which the indexing behaviour applies to.</summary>
        /// <remarks>
        /// According to the service design, all spatial types including <c>LineString</c>, <c>MultiPolygon</c>, <c>Point</c>, and <c>Polygon</c> will be applied to the path.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_gremlin_graph#path CosmosdbGremlinGraph#path}
        /// </remarks>
        [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
        string Path
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbGremlinGraphIndexPolicySpatialIndex), fullyQualifiedName: "azurerm.cosmosdbGremlinGraph.CosmosdbGremlinGraphIndexPolicySpatialIndex")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbGremlinGraph.ICosmosdbGremlinGraphIndexPolicySpatialIndex
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Path for which the indexing behaviour applies to.</summary>
            /// <remarks>
            /// According to the service design, all spatial types including <c>LineString</c>, <c>MultiPolygon</c>, <c>Point</c>, and <c>Polygon</c> will be applied to the path.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_gremlin_graph#path CosmosdbGremlinGraph#path}
            /// </remarks>
            [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
            public string Path
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
