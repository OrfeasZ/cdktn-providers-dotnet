using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.RedisCache
{
    [JsiiInterface(nativeType: typeof(IRedisCacheRedisConfiguration), fullyQualifiedName: "azurerm.redisCache.RedisCacheRedisConfiguration")]
    public interface IRedisCacheRedisConfiguration
    {
        /// <summary>Enable Microsoft Entra (AAD) authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#active_directory_authentication_enabled RedisCache#active_directory_authentication_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "activeDirectoryAuthenticationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ActiveDirectoryAuthenticationEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Enable or disable AOF persistence for this Redis Cache.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_backup_enabled RedisCache#aof_backup_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "aofBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? AofBackupEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>First Storage Account connection string for AOF persistence.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_storage_connection_string_0 RedisCache#aof_storage_connection_string_0}
        /// </remarks>
        [JsiiProperty(name: "aofStorageConnectionString0", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AofStorageConnectionString0
        {
            get
            {
                return null;
            }
        }

        /// <summary>Second Storage Account connection string for AOF persistence.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_storage_connection_string_1 RedisCache#aof_storage_connection_string_1}
        /// </remarks>
        [JsiiProperty(name: "aofStorageConnectionString1", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AofStorageConnectionString1
        {
            get
            {
                return null;
            }
        }

        /// <summary>If set to `false`, the Redis instance will be accessible without authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#authentication_enabled RedisCache#authentication_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "authenticationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? AuthenticationEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Preferred auth method to communicate to Storage Account used for data persistence.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#data_persistence_authentication_method RedisCache#data_persistence_authentication_method}
        /// </remarks>
        [JsiiProperty(name: "dataPersistenceAuthenticationMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DataPersistenceAuthenticationMethod
        {
            get
            {
                return null;
            }
        }

        /// <summary>Value in megabytes reserved to accommodate for memory fragmentation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxfragmentationmemory_reserved RedisCache#maxfragmentationmemory_reserved}
        /// </remarks>
        [JsiiProperty(name: "maxfragmentationmemoryReserved", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxfragmentationmemoryReserved
        {
            get
            {
                return null;
            }
        }

        /// <summary>The max-memory delta for this Redis instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_delta RedisCache#maxmemory_delta}
        /// </remarks>
        [JsiiProperty(name: "maxmemoryDelta", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxmemoryDelta
        {
            get
            {
                return null;
            }
        }

        /// <summary>How Redis will select what to remove when `maxmemory` is reached.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_policy RedisCache#maxmemory_policy}
        /// </remarks>
        [JsiiProperty(name: "maxmemoryPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MaxmemoryPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Value in megabytes reserved for non-cache usage e.g. failover.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_reserved RedisCache#maxmemory_reserved}
        /// </remarks>
        [JsiiProperty(name: "maxmemoryReserved", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxmemoryReserved
        {
            get
            {
                return null;
            }
        }

        /// <summary>Keyspace notifications allows clients to subscribe to Pub/Sub channels to receive events affecting the Redis data set in some way.</summary>
        /// <remarks>
        /// <a href="https://redis.io/topics/notifications#configuration">Reference</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#notify_keyspace_events RedisCache#notify_keyspace_events}
        /// </remarks>
        [JsiiProperty(name: "notifyKeyspaceEvents", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NotifyKeyspaceEvents
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Backup is Enabled. Only supported on Premium SKUs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_enabled RedisCache#rdb_backup_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "rdbBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? RdbBackupEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Backup Frequency in Minutes. Only supported on Premium SKUs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_frequency RedisCache#rdb_backup_frequency}
        /// </remarks>
        [JsiiProperty(name: "rdbBackupFrequency", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RdbBackupFrequency
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum number of snapshots to create as a backup. Only supported for Premium SKUs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_max_snapshot_count RedisCache#rdb_backup_max_snapshot_count}
        /// </remarks>
        [JsiiProperty(name: "rdbBackupMaxSnapshotCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RdbBackupMaxSnapshotCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Connection String to the Storage Account. Only supported for Premium SKUs. In the format: `DefaultEndpointsProtocol=https;BlobEndpoint=${azurerm_storage_account.example.primary_blob_endpoint};AccountName=${azurerm_storage_account.example.name};AccountKey=${azurerm_storage_account.example.primary_access_key}`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_storage_connection_string RedisCache#rdb_storage_connection_string}
        /// </remarks>
        [JsiiProperty(name: "rdbStorageConnectionString", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RdbStorageConnectionString
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Subscription containing the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#storage_account_subscription_id RedisCache#storage_account_subscription_id}
        /// </remarks>
        [JsiiProperty(name: "storageAccountSubscriptionId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StorageAccountSubscriptionId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IRedisCacheRedisConfiguration), fullyQualifiedName: "azurerm.redisCache.RedisCacheRedisConfiguration")]
        internal sealed class _Proxy : DeputyBase, azurerm.RedisCache.IRedisCacheRedisConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Enable Microsoft Entra (AAD) authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#active_directory_authentication_enabled RedisCache#active_directory_authentication_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "activeDirectoryAuthenticationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? ActiveDirectoryAuthenticationEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Enable or disable AOF persistence for this Redis Cache.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_backup_enabled RedisCache#aof_backup_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "aofBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? AofBackupEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>First Storage Account connection string for AOF persistence.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_storage_connection_string_0 RedisCache#aof_storage_connection_string_0}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "aofStorageConnectionString0", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AofStorageConnectionString0
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Second Storage Account connection string for AOF persistence.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#aof_storage_connection_string_1 RedisCache#aof_storage_connection_string_1}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "aofStorageConnectionString1", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AofStorageConnectionString1
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>If set to `false`, the Redis instance will be accessible without authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#authentication_enabled RedisCache#authentication_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "authenticationEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? AuthenticationEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Preferred auth method to communicate to Storage Account used for data persistence.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#data_persistence_authentication_method RedisCache#data_persistence_authentication_method}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dataPersistenceAuthenticationMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DataPersistenceAuthenticationMethod
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Value in megabytes reserved to accommodate for memory fragmentation.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxfragmentationmemory_reserved RedisCache#maxfragmentationmemory_reserved}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxfragmentationmemoryReserved", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxfragmentationmemoryReserved
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The max-memory delta for this Redis instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_delta RedisCache#maxmemory_delta}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxmemoryDelta", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxmemoryDelta
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>How Redis will select what to remove when `maxmemory` is reached.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_policy RedisCache#maxmemory_policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxmemoryPolicy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MaxmemoryPolicy
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Value in megabytes reserved for non-cache usage e.g. failover.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#maxmemory_reserved RedisCache#maxmemory_reserved}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxmemoryReserved", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxmemoryReserved
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Keyspace notifications allows clients to subscribe to Pub/Sub channels to receive events affecting the Redis data set in some way.</summary>
            /// <remarks>
            /// <a href="https://redis.io/topics/notifications#configuration">Reference</a>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#notify_keyspace_events RedisCache#notify_keyspace_events}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "notifyKeyspaceEvents", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NotifyKeyspaceEvents
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether Backup is Enabled. Only supported on Premium SKUs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_enabled RedisCache#rdb_backup_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rdbBackupEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? RdbBackupEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The Backup Frequency in Minutes. Only supported on Premium SKUs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_frequency RedisCache#rdb_backup_frequency}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rdbBackupFrequency", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RdbBackupFrequency
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum number of snapshots to create as a backup. Only supported for Premium SKUs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_backup_max_snapshot_count RedisCache#rdb_backup_max_snapshot_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rdbBackupMaxSnapshotCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RdbBackupMaxSnapshotCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The Connection String to the Storage Account. Only supported for Premium SKUs. In the format: `DefaultEndpointsProtocol=https;BlobEndpoint=${azurerm_storage_account.example.primary_blob_endpoint};AccountName=${azurerm_storage_account.example.name};AccountKey=${azurerm_storage_account.example.primary_access_key}`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#rdb_storage_connection_string RedisCache#rdb_storage_connection_string}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rdbStorageConnectionString", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RdbStorageConnectionString
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Subscription containing the Storage Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/redis_cache#storage_account_subscription_id RedisCache#storage_account_subscription_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "storageAccountSubscriptionId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StorageAccountSubscriptionId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
