using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryCustomDataset
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dataFactoryCustomDataset.DataFactoryCustomDatasetLinkedService")]
    public class DataFactoryCustomDatasetLinkedService : azurerm.DataFactoryCustomDataset.IDataFactoryCustomDatasetLinkedService
    {
        /// <summary>The name of the Data Factory Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_custom_dataset#name DataFactoryCustomDataset#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>A map of parameters to associate with the Data Factory Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_custom_dataset#parameters DataFactoryCustomDataset#parameters}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Parameters
        {
            get;
            set;
        }
    }
}
