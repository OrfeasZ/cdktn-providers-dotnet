using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryIntegrationRuntimeAzureSsis
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisCustomSetupScript")]
    public class DataFactoryIntegrationRuntimeAzureSsisCustomSetupScript : azurerm.DataFactoryIntegrationRuntimeAzureSsis.IDataFactoryIntegrationRuntimeAzureSsisCustomSetupScript
    {
        /// <summary>The blob endpoint for the container which contains a custom setup script that will be run on every node on startup.</summary>
        /// <remarks>
        /// See <a href="https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup">https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup</a> for more information.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#blob_container_uri DataFactoryIntegrationRuntimeAzureSsis#blob_container_uri}
        /// </remarks>
        [JsiiProperty(name: "blobContainerUri", typeJson: "{\"primitive\":\"string\"}")]
        public string BlobContainerUri
        {
            get;
            set;
        }

        /// <summary>A container SAS token that gives access to the files. See [https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup](https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup) for more information.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#sas_token DataFactoryIntegrationRuntimeAzureSsis#sas_token}
        /// </remarks>
        [JsiiProperty(name: "sasToken", typeJson: "{\"primitive\":\"string\"}")]
        public string SasToken
        {
            get;
            set;
        }
    }
}
