using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlElasticpool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlElasticpool.MssqlElasticpoolPerDatabaseSettings")]
    public class MssqlElasticpoolPerDatabaseSettings : azurerm.MssqlElasticpool.IMssqlElasticpoolPerDatabaseSettings
    {
        /// <summary>The maximum capacity any one database can consume.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#max_capacity MssqlElasticpool#max_capacity}
        /// </remarks>
        [JsiiProperty(name: "maxCapacity", typeJson: "{\"primitive\":\"number\"}")]
        public double MaxCapacity
        {
            get;
            set;
        }

        /// <summary>The minimum capacity all databases are guaranteed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_elasticpool#min_capacity MssqlElasticpool#min_capacity}
        /// </remarks>
        [JsiiProperty(name: "minCapacity", typeJson: "{\"primitive\":\"number\"}")]
        public double MinCapacity
        {
            get;
            set;
        }
    }
}
