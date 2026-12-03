using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LogicAppTriggerRecurrence
{
    [JsiiInterface(nativeType: typeof(ILogicAppTriggerRecurrenceSchedule), fullyQualifiedName: "azurerm.logicAppTriggerRecurrence.LogicAppTriggerRecurrenceSchedule")]
    public interface ILogicAppTriggerRecurrenceSchedule
    {
        /// <summary>A list of hours when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_hours LogicAppTriggerRecurrence#at_these_hours}
        /// </remarks>
        [JsiiProperty(name: "atTheseHours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double[]? AtTheseHours
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of minutes when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_minutes LogicAppTriggerRecurrence#at_these_minutes}
        /// </remarks>
        [JsiiProperty(name: "atTheseMinutes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double[]? AtTheseMinutes
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of days when the trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#on_these_days LogicAppTriggerRecurrence#on_these_days}
        /// </remarks>
        [JsiiProperty(name: "onTheseDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? OnTheseDays
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ILogicAppTriggerRecurrenceSchedule), fullyQualifiedName: "azurerm.logicAppTriggerRecurrence.LogicAppTriggerRecurrenceSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.LogicAppTriggerRecurrence.ILogicAppTriggerRecurrenceSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of hours when the trigger should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_hours LogicAppTriggerRecurrence#at_these_hours}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "atTheseHours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
            public double[]? AtTheseHours
            {
                get => GetInstanceProperty<double[]?>();
            }

            /// <summary>A list of minutes when the trigger should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#at_these_minutes LogicAppTriggerRecurrence#at_these_minutes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "atTheseMinutes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}", isOptional: true)]
            public double[]? AtTheseMinutes
            {
                get => GetInstanceProperty<double[]?>();
            }

            /// <summary>A list of days when the trigger should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_trigger_recurrence#on_these_days LogicAppTriggerRecurrence#on_these_days}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "onTheseDays", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? OnTheseDays
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
