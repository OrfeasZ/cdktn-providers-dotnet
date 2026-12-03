using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlDatabase
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlDatabase.MssqlDatabaseImport")]
    public class MssqlDatabaseImport : azurerm.MssqlDatabase.IMssqlDatabaseImport
    {
        /// <summary>The name of the SQL administrator.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#administrator_login MssqlDatabase#administrator_login}
        /// </remarks>
        [JsiiProperty(name: "administratorLogin", typeJson: "{\"primitive\":\"string\"}")]
        public string AdministratorLogin
        {
            get;
            set;
        }

        /// <summary>The password of the SQL administrator.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#administrator_login_password MssqlDatabase#administrator_login_password}
        /// </remarks>
        [JsiiProperty(name: "administratorLoginPassword", typeJson: "{\"primitive\":\"string\"}")]
        public string AdministratorLoginPassword
        {
            get;
            set;
        }

        /// <summary>The type of authentication used to access the server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#authentication_type MssqlDatabase#authentication_type}
        /// </remarks>
        [JsiiProperty(name: "authenticationType", typeJson: "{\"primitive\":\"string\"}")]
        public string AuthenticationType
        {
            get;
            set;
        }

        /// <summary>The access key for the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#storage_key MssqlDatabase#storage_key}
        /// </remarks>
        [JsiiProperty(name: "storageKey", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageKey
        {
            get;
            set;
        }

        /// <summary>The type of access key for the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#storage_key_type MssqlDatabase#storage_key_type}
        /// </remarks>
        [JsiiProperty(name: "storageKeyType", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageKeyType
        {
            get;
            set;
        }

        /// <summary>The blob URI of the .bacpac file.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#storage_uri MssqlDatabase#storage_uri}
        /// </remarks>
        [JsiiProperty(name: "storageUri", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageUri
        {
            get;
            set;
        }

        /// <summary>The resource ID for the Storage Account used to store BACPAC file.</summary>
        /// <remarks>
        /// If set, Private Endpoint connection will be created for the Storage Account. Must match Storage Account used for storage_uri parameter.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#storage_account_id MssqlDatabase#storage_account_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountId
        {
            get;
            set;
        }
    }
}
