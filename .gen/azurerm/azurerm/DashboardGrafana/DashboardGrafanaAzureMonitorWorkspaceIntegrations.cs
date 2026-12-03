using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DashboardGrafana
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.dashboardGrafana.DashboardGrafanaAzureMonitorWorkspaceIntegrations")]
    public class DashboardGrafanaAzureMonitorWorkspaceIntegrations : azurerm.DashboardGrafana.IDashboardGrafanaAzureMonitorWorkspaceIntegrations
    {
        /// <summary>The resource ID of the connected Azure Monitor Workspace.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dashboard_grafana#resource_id DashboardGrafana#resource_id}
        /// </remarks>
        [JsiiProperty(name: "resourceId", typeJson: "{\"primitive\":\"string\"}")]
        public string ResourceId
        {
            get;
            set;
        }
    }
}
