using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataAzurermMachineLearningRegistry
{
    [JsiiInterface(nativeType: typeof(IDataAzurermMachineLearningRegistryTimeouts), fullyQualifiedName: "azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeouts")]
    public interface IDataAzurermMachineLearningRegistryTimeouts
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry#read DataAzurermMachineLearningRegistry#read}.</summary>
        [JsiiProperty(name: "read", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Read
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataAzurermMachineLearningRegistryTimeouts), fullyQualifiedName: "azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeouts")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryTimeouts
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry#read DataAzurermMachineLearningRegistry#read}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "read", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Read
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
