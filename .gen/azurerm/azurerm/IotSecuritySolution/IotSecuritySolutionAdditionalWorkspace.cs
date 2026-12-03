using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.IotSecuritySolution
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.iotSecuritySolution.IotSecuritySolutionAdditionalWorkspace")]
    public class IotSecuritySolutionAdditionalWorkspace : azurerm.IotSecuritySolution.IIotSecuritySolutionAdditionalWorkspace
    {
        /// <summary>A list of data types which are sent to the workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_solution#data_types IotSecuritySolution#data_types}
        /// </remarks>
        [JsiiProperty(name: "dataTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public string[] DataTypes
        {
            get;
            set;
        }

        /// <summary>The resource ID of the Log Analytics Workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iot_security_solution#workspace_id IotSecuritySolution#workspace_id}
        /// </remarks>
        [JsiiProperty(name: "workspaceId", typeJson: "{\"primitive\":\"string\"}")]
        public string WorkspaceId
        {
            get;
            set;
        }
    }
}
