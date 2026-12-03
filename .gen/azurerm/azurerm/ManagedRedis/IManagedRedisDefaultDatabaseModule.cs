using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedRedis
{
    [JsiiInterface(nativeType: typeof(IManagedRedisDefaultDatabaseModule), fullyQualifiedName: "azurerm.managedRedis.ManagedRedisDefaultDatabaseModule")]
    public interface IManagedRedisDefaultDatabaseModule
    {
        /// <summary>The name which should be used for this module.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_redis#name ManagedRedis#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Configuration options for the module (e.g. `ERROR_RATE 0.00 INITIAL_SIZE 400`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_redis#args ManagedRedis#args}
        /// </remarks>
        [JsiiProperty(name: "args", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Args
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IManagedRedisDefaultDatabaseModule), fullyQualifiedName: "azurerm.managedRedis.ManagedRedisDefaultDatabaseModule")]
        internal sealed class _Proxy : DeputyBase, azurerm.ManagedRedis.IManagedRedisDefaultDatabaseModule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name which should be used for this module.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_redis#name ManagedRedis#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Configuration options for the module (e.g. `ERROR_RATE 0.00 INITIAL_SIZE 400`).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_redis#args ManagedRedis#args}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "args", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Args
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
