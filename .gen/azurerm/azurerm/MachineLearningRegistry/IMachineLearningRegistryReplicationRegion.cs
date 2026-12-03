using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MachineLearningRegistry
{
    [JsiiInterface(nativeType: typeof(IMachineLearningRegistryReplicationRegion), fullyQualifiedName: "azurerm.machineLearningRegistry.MachineLearningRegistryReplicationRegion")]
    public interface IMachineLearningRegistryReplicationRegion
    {
        /// <summary>The Azure Region in which to provision the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#location MachineLearningRegistry#location}
        /// </remarks>
        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        string Location
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_hierarchical_namespace_enabled MachineLearningRegistry#system_created_storage_account_hierarchical_namespace_enabled}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "systemCreatedStorageAccountHierarchicalNamespaceEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SystemCreatedStorageAccountHierarchicalNamespaceEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_type MachineLearningRegistry#system_created_storage_account_type}.</summary>
        [JsiiProperty(name: "systemCreatedStorageAccountType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SystemCreatedStorageAccountType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMachineLearningRegistryReplicationRegion), fullyQualifiedName: "azurerm.machineLearningRegistry.MachineLearningRegistryReplicationRegion")]
        internal sealed class _Proxy : DeputyBase, azurerm.MachineLearningRegistry.IMachineLearningRegistryReplicationRegion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Region in which to provision the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#location MachineLearningRegistry#location}
            /// </remarks>
            [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
            public string Location
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_hierarchical_namespace_enabled MachineLearningRegistry#system_created_storage_account_hierarchical_namespace_enabled}.</summary>
            /// <remarks>
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "systemCreatedStorageAccountHierarchicalNamespaceEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SystemCreatedStorageAccountHierarchicalNamespaceEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_type MachineLearningRegistry#system_created_storage_account_type}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "systemCreatedStorageAccountType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SystemCreatedStorageAccountType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
