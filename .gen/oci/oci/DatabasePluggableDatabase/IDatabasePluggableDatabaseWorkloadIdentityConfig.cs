using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DatabasePluggableDatabase
{
    [JsiiInterface(nativeType: typeof(IDatabasePluggableDatabaseWorkloadIdentityConfig), fullyQualifiedName: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfig")]
    public interface IDatabasePluggableDatabaseWorkloadIdentityConfig
    {
        /// <summary>provider_configs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#provider_configs DatabasePluggableDatabase#provider_configs}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "providerConfigs", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ProviderConfigs
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDatabasePluggableDatabaseWorkloadIdentityConfig), fullyQualifiedName: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfig")]
        internal sealed class _Proxy : DeputyBase, oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>provider_configs block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#provider_configs DatabasePluggableDatabase#provider_configs}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "providerConfigs", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? ProviderConfigs
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
