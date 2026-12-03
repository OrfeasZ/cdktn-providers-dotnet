using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbAccount
{
    [JsiiInterface(nativeType: typeof(ICosmosdbAccountRestoreGremlinDatabase), fullyQualifiedName: "azurerm.cosmosdbAccount.CosmosdbAccountRestoreGremlinDatabase")]
    public interface ICosmosdbAccountRestoreGremlinDatabase
    {
        /// <summary>The Gremlin Database name for the restore request.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#name CosmosdbAccount#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>A list of the Graph names for the restore request.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#graph_names CosmosdbAccount#graph_names}
        /// </remarks>
        [JsiiProperty(name: "graphNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? GraphNames
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbAccountRestoreGremlinDatabase), fullyQualifiedName: "azurerm.cosmosdbAccount.CosmosdbAccountRestoreGremlinDatabase")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbAccount.ICosmosdbAccountRestoreGremlinDatabase
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Gremlin Database name for the restore request.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#name CosmosdbAccount#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of the Graph names for the restore request.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#graph_names CosmosdbAccount#graph_names}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "graphNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? GraphNames
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
