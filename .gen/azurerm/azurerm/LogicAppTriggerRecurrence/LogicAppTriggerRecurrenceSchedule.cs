using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LogicAppTriggerRecurrence
{
    [JsiiByValue(fqn: "azurerm.logicAppTriggerRecurrence.LogicAppTriggerRecurrenceSchedule")]
    public class LogicAppTriggerRecurrenceSchedule : azurerm.LogicAppTriggerRecurrence.ILogicAppTriggerRecurrenceSchedule
    {
        /// <summary>A list of hours when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_hours LogicAppTriggerRecurrence#at_these_hours}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "atTheseHours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
        public double[]? AtTheseHours
        {
            get;
            set;
        }

        /// <summary>A list of minutes when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_minutes LogicAppTriggerRecurrence#at_these_minutes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "atTheseMinutes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
        public double[]? AtTheseMinutes
        {
            get;
            set;
        }

        /// <summary>A list of days when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#on_these_days LogicAppTriggerRecurrence#on_these_days}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "onTheseDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? OnTheseDays
        {
            get;
            set;
        }
    }
}
