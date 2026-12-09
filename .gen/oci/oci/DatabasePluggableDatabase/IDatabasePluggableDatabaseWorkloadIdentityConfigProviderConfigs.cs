using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DatabasePluggableDatabase
{
    [JsiiInterface(nativeType: typeof(IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs), fullyQualifiedName: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs")]
    public interface IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#desired_state DatabasePluggableDatabase#desired_state}.</summary>
        [JsiiProperty(name: "desiredState", typeJson: "{\"primitive\":\"string\"}")]
        string DesiredState
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#pluggable_database_provider DatabasePluggableDatabase#pluggable_database_provider}.</summary>
        [JsiiProperty(name: "pluggableDatabaseProvider", typeJson: "{\"primitive\":\"string\"}")]
        string PluggableDatabaseProvider
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs), fullyQualifiedName: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs")]
        internal sealed class _Proxy : DeputyBase, oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#desired_state DatabasePluggableDatabase#desired_state}.</summary>
            [JsiiProperty(name: "desiredState", typeJson: "{\"primitive\":\"string\"}")]
            public string DesiredState
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#pluggable_database_provider DatabasePluggableDatabase#pluggable_database_provider}.</summary>
            [JsiiProperty(name: "pluggableDatabaseProvider", typeJson: "{\"primitive\":\"string\"}")]
            public string PluggableDatabaseProvider
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
