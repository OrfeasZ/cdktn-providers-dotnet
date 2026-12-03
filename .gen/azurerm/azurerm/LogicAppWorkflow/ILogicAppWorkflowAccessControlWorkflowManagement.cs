using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LogicAppWorkflow
{
    [JsiiInterface(nativeType: typeof(ILogicAppWorkflowAccessControlWorkflowManagement), fullyQualifiedName: "azurerm.logicAppWorkflow.LogicAppWorkflowAccessControlWorkflowManagement")]
    public interface ILogicAppWorkflowAccessControlWorkflowManagement
    {
        /// <summary>A list of the allowed caller IP address ranges.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_workflow#allowed_caller_ip_address_range LogicAppWorkflow#allowed_caller_ip_address_range}
        /// </remarks>
        [JsiiProperty(name: "allowedCallerIpAddressRange", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] AllowedCallerIpAddressRange
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ILogicAppWorkflowAccessControlWorkflowManagement), fullyQualifiedName: "azurerm.logicAppWorkflow.LogicAppWorkflowAccessControlWorkflowManagement")]
        internal sealed class _Proxy : DeputyBase, azurerm.LogicAppWorkflow.ILogicAppWorkflowAccessControlWorkflowManagement
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of the allowed caller IP address ranges.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/logic_app_workflow#allowed_caller_ip_address_range LogicAppWorkflow#allowed_caller_ip_address_range}
            /// </remarks>
            [JsiiProperty(name: "allowedCallerIpAddressRange", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] AllowedCallerIpAddressRange
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
