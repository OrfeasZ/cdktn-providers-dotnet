using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryIntegrationRuntimeAzureSsis
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dataFactoryIntegrationRuntimeAzureSsis.DataFactoryIntegrationRuntimeAzureSsisCatalogInfo")]
    public class DataFactoryIntegrationRuntimeAzureSsisCatalogInfo : azurerm.DataFactoryIntegrationRuntimeAzureSsis.IDataFactoryIntegrationRuntimeAzureSsisCatalogInfo
    {
        /// <summary>The endpoint of an Azure SQL Server that will be used to host the SSIS catalog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#server_endpoint DataFactoryIntegrationRuntimeAzureSsis#server_endpoint}
        /// </remarks>
        [JsiiProperty(name: "serverEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        public string ServerEndpoint
        {
            get;
            set;
        }

        /// <summary>Administrator login name for the SQL Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#administrator_login DataFactoryIntegrationRuntimeAzureSsis#administrator_login}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "administratorLogin", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AdministratorLogin
        {
            get;
            set;
        }

        /// <summary>Administrator login password for the SQL Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#administrator_password DataFactoryIntegrationRuntimeAzureSsis#administrator_password}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "administratorPassword", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AdministratorPassword
        {
            get;
            set;
        }

        /// <summary>The dual standby Azure-SSIS Integration Runtime pair with SSISDB failover.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#dual_standby_pair_name DataFactoryIntegrationRuntimeAzureSsis#dual_standby_pair_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dualStandbyPairName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DualStandbyPairName
        {
            get;
            set;
        }

        /// <summary>The name of SQL elastic pool where the database will be created for the SSIS catalog.</summary>
        /// <remarks>
        /// Mutually exclusive with <c>pricing_tier</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#elastic_pool_name DataFactoryIntegrationRuntimeAzureSsis#elastic_pool_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "elasticPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ElasticPoolName
        {
            get;
            set;
        }

        /// <summary>Pricing tier for the database that will be created for the SSIS catalog. Mutually exclusive with `elastic_pool_name`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_integration_runtime_azure_ssis#pricing_tier DataFactoryIntegrationRuntimeAzureSsis#pricing_tier}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "pricingTier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PricingTier
        {
            get;
            set;
        }
    }
}
