using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MysqlFlexibleServer
{
    [JsiiByValue(fqn: "azurerm.mysqlFlexibleServer.MysqlFlexibleServerMaintenanceWindow")]
    public class MysqlFlexibleServerMaintenanceWindow : azurerm.MysqlFlexibleServer.IMysqlFlexibleServerMaintenanceWindow
    {
        /// <summary>The day of week for maintenance window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mysql_flexible_server#day_of_week MysqlFlexibleServer#day_of_week}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DayOfWeek
        {
            get;
            set;
        }

        /// <summary>The start hour for maintenance window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mysql_flexible_server#start_hour MysqlFlexibleServer#start_hour}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startHour", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? StartHour
        {
            get;
            set;
        }

        /// <summary>The start minute for maintenance window.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mysql_flexible_server#start_minute MysqlFlexibleServer#start_minute}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startMinute", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? StartMinute
        {
            get;
            set;
        }
    }
}
