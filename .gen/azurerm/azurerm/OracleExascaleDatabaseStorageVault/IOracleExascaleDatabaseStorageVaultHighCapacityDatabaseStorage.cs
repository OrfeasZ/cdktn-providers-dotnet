using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OracleExascaleDatabaseStorageVault
{
    [JsiiInterface(nativeType: typeof(IOracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage), fullyQualifiedName: "azurerm.oracleExascaleDatabaseStorageVault.OracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage")]
    public interface IOracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage
    {
        /// <summary>Total capacity in gigabytes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_exascale_database_storage_vault#total_size_in_gb OracleExascaleDatabaseStorageVault#total_size_in_gb}
        /// </remarks>
        [JsiiProperty(name: "totalSizeInGb", typeJson: "{\"primitive\":\"number\"}")]
        double TotalSizeInGb
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IOracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage), fullyQualifiedName: "azurerm.oracleExascaleDatabaseStorageVault.OracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage")]
        internal sealed class _Proxy : DeputyBase, azurerm.OracleExascaleDatabaseStorageVault.IOracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Total capacity in gigabytes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_exascale_database_storage_vault#total_size_in_gb OracleExascaleDatabaseStorageVault#total_size_in_gb}
            /// </remarks>
            [JsiiProperty(name: "totalSizeInGb", typeJson: "{\"primitive\":\"number\"}")]
            public double TotalSizeInGb
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
