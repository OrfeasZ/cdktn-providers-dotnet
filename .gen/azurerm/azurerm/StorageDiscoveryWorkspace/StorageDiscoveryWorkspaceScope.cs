using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageDiscoveryWorkspace
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageDiscoveryWorkspace.StorageDiscoveryWorkspaceScope")]
    public class StorageDiscoveryWorkspaceScope : azurerm.StorageDiscoveryWorkspace.IStorageDiscoveryWorkspaceScope
    {
        /// <summary>The display name for this scope.</summary>
        /// <remarks>
        /// Cannot start or end with a number, space, or hyphen, and cannot contain consecutive hyphens or spaces.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_discovery_workspace#display_name StorageDiscoveryWorkspace#display_name}
        /// </remarks>
        [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}")]
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>A set of Azure resource type strings to include in this scope.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_discovery_workspace#resource_types StorageDiscoveryWorkspace#resource_types}
        /// </remarks>
        [JsiiProperty(name: "resourceTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] ResourceTypes
        {
            get;
            set;
        }

        /// <summary>A set of tag keys used to filter resources. Resources with any of these tag keys will be included.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_discovery_workspace#tag_keys_only StorageDiscoveryWorkspace#tag_keys_only}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tagKeysOnly", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? TagKeysOnly
        {
            get;
            set;
        }

        /// <summary>A map of tag key-value pairs that resources must have to be included in this scope.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_discovery_workspace#tags StorageDiscoveryWorkspace#tags}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Tags
        {
            get;
            set;
        }
    }
}
