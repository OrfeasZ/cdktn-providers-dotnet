using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DatabasePluggableDatabase
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs")]
    public class DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs : oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#desired_state DatabasePluggableDatabase#desired_state}.</summary>
        [JsiiProperty(name: "desiredState", typeJson: "{\"primitive\":\"string\"}")]
        public string DesiredState
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#pluggable_database_provider DatabasePluggableDatabase#pluggable_database_provider}.</summary>
        [JsiiProperty(name: "pluggableDatabaseProvider", typeJson: "{\"primitive\":\"string\"}")]
        public string PluggableDatabaseProvider
        {
            get;
            set;
        }
    }
}
