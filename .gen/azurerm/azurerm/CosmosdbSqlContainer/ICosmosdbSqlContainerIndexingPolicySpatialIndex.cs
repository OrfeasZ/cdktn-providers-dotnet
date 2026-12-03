using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbSqlContainer
{
    [JsiiInterface(nativeType: typeof(ICosmosdbSqlContainerIndexingPolicySpatialIndex), fullyQualifiedName: "azurerm.cosmosdbSqlContainer.CosmosdbSqlContainerIndexingPolicySpatialIndex")]
    public interface ICosmosdbSqlContainerIndexingPolicySpatialIndex
    {
        /// <summary>Path for which the indexing behaviour applies to.</summary>
        /// <remarks>
        /// According to the service design, all spatial types including <c>LineString</c>, <c>MultiPolygon</c>, <c>Point</c>, and <c>Polygon</c> will be applied to the path.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#path CosmosdbSqlContainer#path}
        /// </remarks>
        [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
        string Path
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbSqlContainerIndexingPolicySpatialIndex), fullyQualifiedName: "azurerm.cosmosdbSqlContainer.CosmosdbSqlContainerIndexingPolicySpatialIndex")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbSqlContainer.ICosmosdbSqlContainerIndexingPolicySpatialIndex
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Path for which the indexing behaviour applies to.</summary>
            /// <remarks>
            /// According to the service design, all spatial types including <c>LineString</c>, <c>MultiPolygon</c>, <c>Point</c>, and <c>Polygon</c> will be applied to the path.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_sql_container#path CosmosdbSqlContainer#path}
            /// </remarks>
            [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
            public string Path
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
