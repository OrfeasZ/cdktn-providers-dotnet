using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlManagedDatabase
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlManagedDatabase.MssqlManagedDatabasePointInTimeRestore")]
    public class MssqlManagedDatabasePointInTimeRestore : azurerm.MssqlManagedDatabase.IMssqlManagedDatabasePointInTimeRestore
    {
        /// <summary>The point in time for the restore from `source_database_id`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#restore_point_in_time MssqlManagedDatabase#restore_point_in_time}
        /// </remarks>
        [JsiiProperty(name: "restorePointInTime", typeJson: "{\"primitive\":\"string\"}")]
        public string RestorePointInTime
        {
            get;
            set;
        }

        /// <summary>The source database ID that will be used to restore from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_database#source_database_id MssqlManagedDatabase#source_database_id}
        /// </remarks>
        [JsiiProperty(name: "sourceDatabaseId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceDatabaseId
        {
            get;
            set;
        }
    }
}
