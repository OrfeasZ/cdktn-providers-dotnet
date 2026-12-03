using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryIntegrationRuntimeAzureSsis
{
    [JsiiByValue(fqn: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale")]
    public class DataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale : azurerm.DataFactoryIntegrationRuntimeAzureSsis.IDataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale
    {
        /// <summary>The number of the external nodes, which should be greater than `0` and less than `11`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_external_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_external_nodes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "numberOfExternalNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NumberOfExternalNodes
        {
            get;
            set;
        }

        /// <summary>The number of the pipeline nodes, which should be greater than `0` and less than `11`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_pipeline_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_pipeline_nodes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "numberOfPipelineNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? NumberOfPipelineNodes
        {
            get;
            set;
        }

        /// <summary>The time to live (in minutes) setting of integration runtime which will execute copy activity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#time_to_live DataFactoryIntegrationRuntimeAzureSsis#time_to_live}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TimeToLive
        {
            get;
            set;
        }
    }
}
