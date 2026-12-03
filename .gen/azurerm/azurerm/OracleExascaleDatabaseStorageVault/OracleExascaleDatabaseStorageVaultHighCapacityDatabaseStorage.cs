using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OracleExascaleDatabaseStorageVault
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.oracleExascaleDatabaseStorageVault.OracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage")]
    public class OracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage : azurerm.OracleExascaleDatabaseStorageVault.IOracleExascaleDatabaseStorageVaultHighCapacityDatabaseStorage
    {
        /// <summary>Total capacity in gigabytes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_exascale_database_storage_vault#total_size_in_gb OracleExascaleDatabaseStorageVault#total_size_in_gb}
        /// </remarks>
        [JsiiProperty(name: "totalSizeInGb", typeJson: "{\"primitive\":\"number\"}")]
        public double TotalSizeInGb
        {
            get;
            set;
        }
    }
}
