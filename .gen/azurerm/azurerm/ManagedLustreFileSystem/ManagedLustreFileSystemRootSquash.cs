using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedLustreFileSystem
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemRootSquash")]
    public class ManagedLustreFileSystemRootSquash : azurerm.ManagedLustreFileSystem.IManagedLustreFileSystemRootSquash
    {
        /// <summary>Squash mode of the AML file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#mode ManagedLustreFileSystem#mode}
        /// </remarks>
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
        public string Mode
        {
            get;
            set;
        }

        /// <summary>NID IP Address list(s) to be added to the TrustedSystems, separated by semicolons.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#no_squash_nids ManagedLustreFileSystem#no_squash_nids}
        /// </remarks>
        [JsiiProperty(name: "noSquashNids", typeJson: "{\"primitive\":\"string\"}")]
        public string NoSquashNids
        {
            get;
            set;
        }

        /// <summary>The GID to be used for the root squash.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_gid ManagedLustreFileSystem#squash_gid}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "squashGid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SquashGid
        {
            get;
            set;
        }

        /// <summary>The UID to be used for the root squash.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_uid ManagedLustreFileSystem#squash_uid}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "squashUid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SquashUid
        {
            get;
            set;
        }
    }
}
