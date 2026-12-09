using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DatabasePluggableDatabase
{
    [JsiiByValue(fqn: "oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfig")]
    public class DatabasePluggableDatabaseWorkloadIdentityConfig : oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfig
    {
        private object? _providerConfigs;

        /// <summary>provider_configs block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/database_pluggable_database#provider_configs DatabasePluggableDatabase#provider_configs}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "providerConfigs", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.databasePluggableDatabase.DatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? ProviderConfigs
        {
            get => _providerConfigs;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.DatabasePluggableDatabase.IDatabasePluggableDatabaseWorkloadIdentityConfigProviderConfigs).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _providerConfigs = value;
            }
        }
    }
}
