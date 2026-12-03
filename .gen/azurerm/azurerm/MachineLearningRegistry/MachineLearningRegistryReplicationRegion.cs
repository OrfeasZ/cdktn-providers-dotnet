using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MachineLearningRegistry
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.machineLearningRegistry.MachineLearningRegistryReplicationRegion")]
    public class MachineLearningRegistryReplicationRegion : azurerm.MachineLearningRegistry.IMachineLearningRegistryReplicationRegion
    {
        /// <summary>The Azure Region in which to provision the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#location MachineLearningRegistry#location}
        /// </remarks>
        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        public string Location
        {
            get;
            set;
        }

        private object? _systemCreatedStorageAccountHierarchicalNamespaceEnabled;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_hierarchical_namespace_enabled MachineLearningRegistry#system_created_storage_account_hierarchical_namespace_enabled}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "systemCreatedStorageAccountHierarchicalNamespaceEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? SystemCreatedStorageAccountHierarchicalNamespaceEnabled
        {
            get => _systemCreatedStorageAccountHierarchicalNamespaceEnabled;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _systemCreatedStorageAccountHierarchicalNamespaceEnabled = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/machine_learning_registry#system_created_storage_account_type MachineLearningRegistry#system_created_storage_account_type}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "systemCreatedStorageAccountType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SystemCreatedStorageAccountType
        {
            get;
            set;
        }
    }
}
