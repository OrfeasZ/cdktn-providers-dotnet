using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlElasticpool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlElasticpool.MssqlElasticpoolSku")]
    public class MssqlElasticpoolSku : azurerm.MssqlElasticpool.IMssqlElasticpoolSku
    {
        /// <summary>The scale up/out capacity, representing server's compute units.</summary>
        /// <remarks>
        /// For more information see the documentation for your Elasticpool configuration: <a href="https://learn.microsoft.com/azure/sql-database/sql-database-vcore-resource-limits-elastic-pools">vCore-based</a> or <a href="https://learn.microsoft.com/azure/sql-database/sql-database-dtu-resource-limits-elastic-pools">DTU-based</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#capacity MssqlElasticpool#capacity}
        /// </remarks>
        [JsiiProperty(name: "capacity", typeJson: "{\"primitive\":\"number\"}")]
        public double Capacity
        {
            get;
            set;
        }

        /// <summary>The SKU Name for this Elasticpool.</summary>
        /// <remarks>
        /// The name of the SKU, will be either <c>vCore</c> based or <c>DTU</c> based. Possible <c>DTU</c> based values are <c>BasicPool</c>, <c>StandardPool</c>, <c>PremiumPool</c> while possible <c>vCore</c> based values are <c>GP_Gen4</c>, <c>GP_Gen5</c>, <c>GP_Fsv2</c>, <c>GP_DC</c>, <c>BC_Gen4</c>, <c>BC_Gen5</c>, <c>BC_DC</c>, <c>HS_PRMS</c>, <c>HS_MOPRMS</c>, or <c>HS_Gen5</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#name MssqlElasticpool#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The tier of the particular SKU. For more information see the documentation for your Elasticpool configuration: [vCore-based](https://learn.microsoft.com/azure/sql-database/sql-database-vcore-resource-limits-elastic-pools) or [DTU-based](https://learn.microsoft.com/azure/sql-database/sql-database-dtu-resource-limits-elastic-pools).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#tier MssqlElasticpool#tier}
        /// </remarks>
        [JsiiProperty(name: "tier", typeJson: "{\"primitive\":\"string\"}")]
        public string Tier
        {
            get;
            set;
        }

        /// <summary>The `family` of hardware `Gen4`, `Gen5`, `Fsv2`, `MOPRMS`, `PRMS`, or `DC`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#family MssqlElasticpool#family}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "family", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Family
        {
            get;
            set;
        }
    }
}
