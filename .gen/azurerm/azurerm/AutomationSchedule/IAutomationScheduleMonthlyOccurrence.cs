using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomationSchedule
{
    [JsiiInterface(nativeType: typeof(IAutomationScheduleMonthlyOccurrence), fullyQualifiedName: "azurerm.automationSchedule.AutomationScheduleMonthlyOccurrence")]
    public interface IAutomationScheduleMonthlyOccurrence
    {
        /// <summary>Day of the occurrence.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#day AutomationSchedule#day}
        /// </remarks>
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
        string Day
        {
            get;
        }

        /// <summary>Occurrence of the week within the month. `-1` for last week within the month.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#occurrence AutomationSchedule#occurrence}
        /// </remarks>
        [JsiiProperty(name: "occurrence", typeJson: "{\"primitive\":\"number\"}")]
        double Occurrence
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IAutomationScheduleMonthlyOccurrence), fullyQualifiedName: "azurerm.automationSchedule.AutomationScheduleMonthlyOccurrence")]
        internal sealed class _Proxy : DeputyBase, azurerm.AutomationSchedule.IAutomationScheduleMonthlyOccurrence
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Day of the occurrence.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#day AutomationSchedule#day}
            /// </remarks>
            [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
            public string Day
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Occurrence of the week within the month. `-1` for last week within the month.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_schedule#occurrence AutomationSchedule#occurrence}
            /// </remarks>
            [JsiiProperty(name: "occurrence", typeJson: "{\"primitive\":\"number\"}")]
            public double Occurrence
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
