using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomationSchedule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.automationSchedule.AutomationScheduleMonthlyOccurrence")]
    public class AutomationScheduleMonthlyOccurrence : azurerm.AutomationSchedule.IAutomationScheduleMonthlyOccurrence
    {
        /// <summary>Day of the occurrence.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#day AutomationSchedule#day}
        /// </remarks>
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
        public string Day
        {
            get;
            set;
        }

        /// <summary>Occurrence of the week within the month. `-1` for last week within the month.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#occurrence AutomationSchedule#occurrence}
        /// </remarks>
        [JsiiProperty(name: "occurrence", typeJson: "{\"primitive\":\"number\"}")]
        public double Occurrence
        {
            get;
            set;
        }
    }
}
