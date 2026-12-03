using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourceDeploymentScriptAzureCli
{
    [JsiiByValue(fqn: "azurerm.resourceDeploymentScriptAzureCli.ResourceDeploymentScriptAzureCliContainer")]
    public class ResourceDeploymentScriptAzureCliContainer : azurerm.ResourceDeploymentScriptAzureCli.IResourceDeploymentScriptAzureCliContainer
    {
        /// <summary>Container Group name, if not specified then the name will get auto-generated.</summary>
        /// <remarks>
        /// For more information, refer to the <a href="https://learn.microsoft.com/rest/api/resources/deployment-scripts/create?tabs=HTTP#containerconfiguration">Container Configuration</a> documentation.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_deployment_script_azure_cli#container_group_name ResourceDeploymentScriptAzureCli#container_group_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "containerGroupName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ContainerGroupName
        {
            get;
            set;
        }
    }
}
