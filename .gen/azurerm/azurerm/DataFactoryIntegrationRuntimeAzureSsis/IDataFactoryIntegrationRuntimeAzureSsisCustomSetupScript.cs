using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryIntegrationRuntimeAzureSsis
{
    [JsiiInterface(nativeType: typeof(IDataFactoryIntegrationRuntimeAzureSsisCustomSetupScript), fullyQualifiedName: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisCustomSetupScript")]
    public interface IDataFactoryIntegrationRuntimeAzureSsisCustomSetupScript
    {
        /// <summary>The blob endpoint for the container which contains a custom setup script that will be run on every node on startup.</summary>
        /// <remarks>
        /// See <a href="https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup">https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup</a> for more information.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#blob_container_uri DataFactoryIntegrationRuntimeAzureSsis#blob_container_uri}
        /// </remarks>
        [JsiiProperty(name: "blobContainerUri", typeJson: "{\"primitive\":\"string\"}")]
        string BlobContainerUri
        {
            get;
        }

        /// <summary>A container SAS token that gives access to the files. See [https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup](https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup) for more information.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#sas_token DataFactoryIntegrationRuntimeAzureSsis#sas_token}
        /// </remarks>
        [JsiiProperty(name: "sasToken", typeJson: "{\"primitive\":\"string\"}")]
        string SasToken
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDataFactoryIntegrationRuntimeAzureSsisCustomSetupScript), fullyQualifiedName: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisCustomSetupScript")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataFactoryIntegrationRuntimeAzureSsis.IDataFactoryIntegrationRuntimeAzureSsisCustomSetupScript
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The blob endpoint for the container which contains a custom setup script that will be run on every node on startup.</summary>
            /// <remarks>
            /// See <a href="https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup">https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup</a> for more information.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#blob_container_uri DataFactoryIntegrationRuntimeAzureSsis#blob_container_uri}
            /// </remarks>
            [JsiiProperty(name: "blobContainerUri", typeJson: "{\"primitive\":\"string\"}")]
            public string BlobContainerUri
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A container SAS token that gives access to the files. See [https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup](https://learn.microsoft.com/azure/data-factory/how-to-configure-azure-ssis-ir-custom-setup) for more information.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#sas_token DataFactoryIntegrationRuntimeAzureSsis#sas_token}
            /// </remarks>
            [JsiiProperty(name: "sasToken", typeJson: "{\"primitive\":\"string\"}")]
            public string SasToken
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
