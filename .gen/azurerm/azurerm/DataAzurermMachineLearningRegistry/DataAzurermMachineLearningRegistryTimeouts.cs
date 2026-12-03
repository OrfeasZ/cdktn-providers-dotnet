using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataAzurermMachineLearningRegistry
{
    [JsiiByValue(fqn: "azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeouts")]
    public class DataAzurermMachineLearningRegistryTimeouts : azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryTimeouts
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry#read DataAzurermMachineLearningRegistry#read}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "read", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Read
        {
            get;
            set;
        }
    }
}
