using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerGroup.ContainerGroupDiagnosticsLogAnalytics")]
    public class ContainerGroupDiagnosticsLogAnalytics : azurerm.ContainerGroup.IContainerGroupDiagnosticsLogAnalytics
    {
        /// <summary>The Workspace ID of the Log Analytics Workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#workspace_id ContainerGroup#workspace_id}
        /// </remarks>
        [JsiiProperty(name: "workspaceId", typeJson: "{\"primitive\":\"string\"}")]
        public string WorkspaceId
        {
            get;
            set;
        }

        /// <summary>The Workspace Key of the Log Analytics Workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#workspace_key ContainerGroup#workspace_key}
        /// </remarks>
        [JsiiProperty(name: "workspaceKey", typeJson: "{\"primitive\":\"string\"}")]
        public string WorkspaceKey
        {
            get;
            set;
        }

        /// <summary>The log type which should be used.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#log_type ContainerGroup#log_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LogType
        {
            get;
            set;
        }

        /// <summary>Any metadata required for Log Analytics.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#metadata ContainerGroup#metadata}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "metadata", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Metadata
        {
            get;
            set;
        }
    }
}
