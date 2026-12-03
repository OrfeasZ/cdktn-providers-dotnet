using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageTable
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageTable.StorageTableAclAccessPolicy")]
    public class StorageTableAclAccessPolicy : azurerm.StorageTable.IStorageTableAclAccessPolicy
    {
        /// <summary>The ISO8061 UTC time at which this Access Policy should be valid until.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#expiry StorageTable#expiry}
        /// </remarks>
        [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}")]
        public string Expiry
        {
            get;
            set;
        }

        /// <summary>The permissions which should associated with this Shared Identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#permissions StorageTable#permissions}
        /// </remarks>
        [JsiiProperty(name: "permissions", typeJson: "{\"primitive\":\"string\"}")]
        public string Permissions
        {
            get;
            set;
        }

        /// <summary>The ISO8061 UTC time at which this Access Policy should be valid from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_table#start StorageTable#start}
        /// </remarks>
        [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}")]
        public string Start
        {
            get;
            set;
        }
    }
}
