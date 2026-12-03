using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryTriggerSchedule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dataFactoryTriggerSchedule.DataFactoryTriggerScheduleScheduleMonthly")]
    public class DataFactoryTriggerScheduleScheduleMonthly : azurerm.DataFactoryTriggerSchedule.IDataFactoryTriggerScheduleScheduleMonthly
    {
        /// <summary>The day of the week on which the trigger runs.</summary>
        /// <remarks>
        /// For example, a <c>monthly</c> property with a <c>weekday</c> value of <c>Sunday</c> means every Sunday of the month.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_schedule#weekday DataFactoryTriggerSchedule#weekday}
        /// </remarks>
        [JsiiProperty(name: "weekday", typeJson: "{\"primitive\":\"string\"}")]
        public string Weekday
        {
            get;
            set;
        }

        /// <summary>The occurrence of the specified day during the month.</summary>
        /// <remarks>
        /// For example, a <c>monthly</c> property with <c>weekday</c> and <c>week</c> values of <c>Sunday, -1</c> means the last Sunday of the month.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_schedule#week DataFactoryTriggerSchedule#week}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "week", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Week
        {
            get;
            set;
        }
    }
}
