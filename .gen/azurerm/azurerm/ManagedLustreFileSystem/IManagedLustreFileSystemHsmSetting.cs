using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ManagedLustreFileSystem
{
    [JsiiInterface(nativeType: typeof(IManagedLustreFileSystemHsmSetting), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemHsmSetting")]
    public interface IManagedLustreFileSystemHsmSetting
    {
        /// <summary>The resource ID of the Storage Container that is used for hydrating the namespace and archiving from the namespace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#container_id ManagedLustreFileSystem#container_id}
        /// </remarks>
        [JsiiProperty(name: "containerId", typeJson: "{\"primitive\":\"string\"}")]
        string ContainerId
        {
            get;
        }

        /// <summary>The resource ID of the Storage Container that is used for logging events and errors.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#logging_container_id ManagedLustreFileSystem#logging_container_id}
        /// </remarks>
        [JsiiProperty(name: "loggingContainerId", typeJson: "{\"primitive\":\"string\"}")]
        string LoggingContainerId
        {
            get;
        }

        /// <summary>The import prefix for the Azure Managed Lustre File System.</summary>
        /// <remarks>
        /// Only blobs in the non-logging container that start with this path/prefix get hydrated into the cluster namespace.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#import_prefix ManagedLustreFileSystem#import_prefix}
        /// </remarks>
        [JsiiProperty(name: "importPrefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ImportPrefix
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IManagedLustreFileSystemHsmSetting), fullyQualifiedName: "azurerm.managedLustreFileSystem.ManagedLustreFileSystemHsmSetting")]
        internal sealed class _Proxy : DeputyBase, azurerm.ManagedLustreFileSystem.IManagedLustreFileSystemHsmSetting
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The resource ID of the Storage Container that is used for hydrating the namespace and archiving from the namespace.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#container_id ManagedLustreFileSystem#container_id}
            /// </remarks>
            [JsiiProperty(name: "containerId", typeJson: "{\"primitive\":\"string\"}")]
            public string ContainerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The resource ID of the Storage Container that is used for logging events and errors.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#logging_container_id ManagedLustreFileSystem#logging_container_id}
            /// </remarks>
            [JsiiProperty(name: "loggingContainerId", typeJson: "{\"primitive\":\"string\"}")]
            public string LoggingContainerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The import prefix for the Azure Managed Lustre File System.</summary>
            /// <remarks>
            /// Only blobs in the non-logging container that start with this path/prefix get hydrated into the cluster namespace.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/managed_lustre_file_system#import_prefix ManagedLustreFileSystem#import_prefix}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "importPrefix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ImportPrefix
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
