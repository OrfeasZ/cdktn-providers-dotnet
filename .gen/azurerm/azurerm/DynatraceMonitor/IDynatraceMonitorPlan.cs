using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DynatraceMonitor
{
    [JsiiInterface(nativeType: typeof(IDynatraceMonitorPlan), fullyQualifiedName: "azurerm.dynatraceMonitor.DynatraceMonitorPlan")]
    public interface IDynatraceMonitorPlan
    {
        /// <summary>Plan ID as published by Dynatrace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#plan DynatraceMonitor#plan}
        /// </remarks>
        [JsiiProperty(name: "plan", typeJson: "{\"primitive\":\"string\"}")]
        string Plan
        {
            get;
        }

        /// <summary>Different billing cycles.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#billing_cycle DynatraceMonitor#billing_cycle}
        /// </remarks>
        [JsiiProperty(name: "billingCycle", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BillingCycle
        {
            get
            {
                return null;
            }
        }

        /// <summary>Different usage type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#usage_type DynatraceMonitor#usage_type}
        /// </remarks>
        [JsiiProperty(name: "usageType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UsageType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDynatraceMonitorPlan), fullyQualifiedName: "azurerm.dynatraceMonitor.DynatraceMonitorPlan")]
        internal sealed class _Proxy : DeputyBase, azurerm.DynatraceMonitor.IDynatraceMonitorPlan
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Plan ID as published by Dynatrace.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#plan DynatraceMonitor#plan}
            /// </remarks>
            [JsiiProperty(name: "plan", typeJson: "{\"primitive\":\"string\"}")]
            public string Plan
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Different billing cycles.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#billing_cycle DynatraceMonitor#billing_cycle}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "billingCycle", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BillingCycle
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Different usage type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_monitor#usage_type DynatraceMonitor#usage_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "usageType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UsageType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
