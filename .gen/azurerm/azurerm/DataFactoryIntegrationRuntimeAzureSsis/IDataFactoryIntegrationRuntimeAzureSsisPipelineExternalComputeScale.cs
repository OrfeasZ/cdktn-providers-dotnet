using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryIntegrationRuntimeAzureSsis
{
    [JsiiInterface(nativeType: typeof(IDataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale), fullyQualifiedName: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale")]
    public interface IDataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale
    {
        /// <summary>The number of the external nodes, which should be greater than `0` and less than `11`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_external_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_external_nodes}
        /// </remarks>
        [JsiiProperty(name: "numberOfExternalNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NumberOfExternalNodes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of the pipeline nodes, which should be greater than `0` and less than `11`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_pipeline_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_pipeline_nodes}
        /// </remarks>
        [JsiiProperty(name: "numberOfPipelineNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? NumberOfPipelineNodes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The time to live (in minutes) setting of integration runtime which will execute copy activity.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#time_to_live DataFactoryIntegrationRuntimeAzureSsis#time_to_live}
        /// </remarks>
        [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TimeToLive
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale), fullyQualifiedName: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataFactoryIntegrationRuntimeAzureSsis.IDataFactoryIntegrationRuntimeAzureSsisPipelineExternalComputeScale
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of the external nodes, which should be greater than `0` and less than `11`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_external_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_external_nodes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "numberOfExternalNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NumberOfExternalNodes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of the pipeline nodes, which should be greater than `0` and less than `11`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#number_of_pipeline_nodes DataFactoryIntegrationRuntimeAzureSsis#number_of_pipeline_nodes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "numberOfPipelineNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? NumberOfPipelineNodes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The time to live (in minutes) setting of integration runtime which will execute copy activity.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#time_to_live DataFactoryIntegrationRuntimeAzureSsis#time_to_live}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? TimeToLive
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
