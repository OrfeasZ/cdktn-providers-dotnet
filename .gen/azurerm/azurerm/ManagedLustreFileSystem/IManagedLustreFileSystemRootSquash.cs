using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedLustreFileSystem
{
    [JsiiInterface(nativeType: typeof(IManagedLustreFileSystemRootSquash), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemRootSquash")]
    public interface IManagedLustreFileSystemRootSquash
    {
        /// <summary>Squash mode of the AML file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#mode ManagedLustreFileSystem#mode}
        /// </remarks>
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
        string Mode
        {
            get;
        }

        /// <summary>NID IP Address list(s) to be added to the TrustedSystems, separated by semicolons.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#no_squash_nids ManagedLustreFileSystem#no_squash_nids}
        /// </remarks>
        [JsiiProperty(name: "noSquashNids", typeJson: "{\"primitive\":\"string\"}")]
        string NoSquashNids
        {
            get;
        }

        /// <summary>The GID to be used for the root squash.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_gid ManagedLustreFileSystem#squash_gid}
        /// </remarks>
        [JsiiProperty(name: "squashGid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SquashGid
        {
            get
            {
                return null;
            }
        }

        /// <summary>The UID to be used for the root squash.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_uid ManagedLustreFileSystem#squash_uid}
        /// </remarks>
        [JsiiProperty(name: "squashUid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SquashUid
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IManagedLustreFileSystemRootSquash), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemRootSquash")]
        internal sealed class _Proxy : DeputyBase, azurerm.ManagedLustreFileSystem.IManagedLustreFileSystemRootSquash
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Squash mode of the AML file system.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#mode ManagedLustreFileSystem#mode}
            /// </remarks>
            [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
            public string Mode
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>NID IP Address list(s) to be added to the TrustedSystems, separated by semicolons.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#no_squash_nids ManagedLustreFileSystem#no_squash_nids}
            /// </remarks>
            [JsiiProperty(name: "noSquashNids", typeJson: "{\"primitive\":\"string\"}")]
            public string NoSquashNids
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The GID to be used for the root squash.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_gid ManagedLustreFileSystem#squash_gid}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "squashGid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SquashGid
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The UID to be used for the root squash.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#squash_uid ManagedLustreFileSystem#squash_uid}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "squashUid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SquashUid
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
