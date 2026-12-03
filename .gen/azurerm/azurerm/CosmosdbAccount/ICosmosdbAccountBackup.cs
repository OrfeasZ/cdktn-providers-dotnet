using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CosmosdbAccount
{
    [JsiiInterface(nativeType: typeof(ICosmosdbAccountBackup), fullyQualifiedName: "azurerm.cosmosdbAccount.CosmosdbAccountBackup")]
    public interface ICosmosdbAccountBackup
    {
        /// <summary>The type of the `backup`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#type CosmosdbAccount#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        /// <summary>The interval in minutes between two backups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#interval_in_minutes CosmosdbAccount#interval_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "intervalInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? IntervalInMinutes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The time in hours that each backup is retained.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#retention_in_hours CosmosdbAccount#retention_in_hours}
        /// </remarks>
        [JsiiProperty(name: "retentionInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RetentionInHours
        {
            get
            {
                return null;
            }
        }

        /// <summary>The storage redundancy is used to indicate the type of backup residency.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#storage_redundancy CosmosdbAccount#storage_redundancy}
        /// </remarks>
        [JsiiProperty(name: "storageRedundancy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StorageRedundancy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The continuous backup tier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#tier CosmosdbAccount#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Tier
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICosmosdbAccountBackup), fullyQualifiedName: "azurerm.cosmosdbAccount.CosmosdbAccountBackup")]
        internal sealed class _Proxy : DeputyBase, azurerm.CosmosdbAccount.ICosmosdbAccountBackup
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The type of the `backup`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#type CosmosdbAccount#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The interval in minutes between two backups.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#interval_in_minutes CosmosdbAccount#interval_in_minutes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "intervalInMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? IntervalInMinutes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The time in hours that each backup is retained.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#retention_in_hours CosmosdbAccount#retention_in_hours}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "retentionInHours", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RetentionInHours
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The storage redundancy is used to indicate the type of backup residency.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#storage_redundancy CosmosdbAccount#storage_redundancy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "storageRedundancy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StorageRedundancy
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The continuous backup tier.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cosmosdb_account#tier CosmosdbAccount#tier}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Tier
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
