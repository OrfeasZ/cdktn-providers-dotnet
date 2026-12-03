using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActionGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorActionGroup.MonitorActionGroupItsmReceiver")]
    public class MonitorActionGroupItsmReceiver : azurerm.MonitorActionGroup.IMonitorActionGroupItsmReceiver
    {
        /// <summary>The unique connection identifier of the ITSM connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#connection_id MonitorActionGroup#connection_id}
        /// </remarks>
        [JsiiProperty(name: "connectionId", typeJson: "{\"primitive\":\"string\"}")]
        public string ConnectionId
        {
            get;
            set;
        }

        /// <summary>The name of the ITSM receiver.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#name MonitorActionGroup#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The region of the workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#region MonitorActionGroup#region}
        /// </remarks>
        [JsiiProperty(name: "region", typeJson: "{\"primitive\":\"string\"}")]
        public string Region
        {
            get;
            set;
        }

        /// <summary>A JSON blob for the configurations of the ITSM action.</summary>
        /// <remarks>
        /// CreateMultipleWorkItems option will be part of this blob as well.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#ticket_configuration MonitorActionGroup#ticket_configuration}
        /// </remarks>
        [JsiiProperty(name: "ticketConfiguration", typeJson: "{\"primitive\":\"string\"}")]
        public string TicketConfiguration
        {
            get;
            set;
        }

        /// <summary>The Azure Log Analytics Workspace ID where this connection is defined. Format is `&lt;subscription id&gt;|&lt;workspace id&gt;`, for example `00000000-0000-0000-0000-000000000000|00000000-0000-0000-0000-000000000000`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_action_group#workspace_id MonitorActionGroup#workspace_id}
        /// </remarks>
        [JsiiProperty(name: "workspaceId", typeJson: "{\"primitive\":\"string\"}")]
        public string WorkspaceId
        {
            get;
            set;
        }
    }
}
