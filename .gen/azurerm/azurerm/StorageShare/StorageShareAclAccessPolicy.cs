using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageShare
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageShare.StorageShareAclAccessPolicy")]
    public class StorageShareAclAccessPolicy : azurerm.StorageShare.IStorageShareAclAccessPolicy
    {
        /// <summary>The permissions which should be associated with this Shared Identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_share#permissions StorageShare#permissions}
        /// </remarks>
        [JsiiProperty(name: "permissions", typeJson: "{\"primitive\":\"string\"}")]
        public string Permissions
        {
            get;
            set;
        }

        /// <summary>The time at which this Access Policy should be valid until, in RFC3339 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_share#expiry StorageShare#expiry}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Expiry
        {
            get;
            set;
        }

        /// <summary>The time at which this Access Policy should be valid from, in RFC3339 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_share#start StorageShare#start}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Start
        {
            get;
            set;
        }
    }
}
