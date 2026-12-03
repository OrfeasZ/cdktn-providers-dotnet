using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlFailoverGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlFailoverGroup.MssqlFailoverGroupReadWriteEndpointFailoverPolicy")]
    public class MssqlFailoverGroupReadWriteEndpointFailoverPolicy : azurerm.MssqlFailoverGroup.IMssqlFailoverGroupReadWriteEndpointFailoverPolicy
    {
        /// <summary>The failover policy of the read-write endpoint for the failover group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_failover_group#mode MssqlFailoverGroup#mode}
        /// </remarks>
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
        public string Mode
        {
            get;
            set;
        }

        /// <summary>The grace period in minutes, before failover with data loss is attempted for the read-write endpoint.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_failover_group#grace_minutes MssqlFailoverGroup#grace_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "graceMinutes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? GraceMinutes
        {
            get;
            set;
        }
    }
}
