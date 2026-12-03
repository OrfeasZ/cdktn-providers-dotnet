using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageTable
{
    [JsiiInterface(nativeType: typeof(IStorageTableAclAccessPolicy), fullyQualifiedName: "azurerm.storageTable.StorageTableAclAccessPolicy")]
    public interface IStorageTableAclAccessPolicy
    {
        /// <summary>The ISO8061 UTC time at which this Access Policy should be valid until.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#expiry StorageTable#expiry}
        /// </remarks>
        [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}")]
        string Expiry
        {
            get;
        }

        /// <summary>The permissions which should associated with this Shared Identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#permissions StorageTable#permissions}
        /// </remarks>
        [JsiiProperty(name: "permissions", typeJson: "{\"primitive\":\"string\"}")]
        string Permissions
        {
            get;
        }

        /// <summary>The ISO8061 UTC time at which this Access Policy should be valid from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#start StorageTable#start}
        /// </remarks>
        [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}")]
        string Start
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageTableAclAccessPolicy), fullyQualifiedName: "azurerm.storageTable.StorageTableAclAccessPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageTable.IStorageTableAclAccessPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ISO8061 UTC time at which this Access Policy should be valid until.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#expiry StorageTable#expiry}
            /// </remarks>
            [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}")]
            public string Expiry
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The permissions which should associated with this Shared Identifier.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#permissions StorageTable#permissions}
            /// </remarks>
            [JsiiProperty(name: "permissions", typeJson: "{\"primitive\":\"string\"}")]
            public string Permissions
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ISO8061 UTC time at which this Access Policy should be valid from.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#start StorageTable#start}
            /// </remarks>
            [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}")]
            public string Start
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
