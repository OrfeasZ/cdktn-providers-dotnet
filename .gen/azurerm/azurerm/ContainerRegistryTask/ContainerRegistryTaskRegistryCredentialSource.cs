using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerRegistryTask.ContainerRegistryTaskRegistryCredentialSource")]
    public class ContainerRegistryTaskRegistryCredentialSource : azurerm.ContainerRegistryTask.IContainerRegistryTaskRegistryCredentialSource
    {
        /// <summary>The login mode for the source registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#login_mode ContainerRegistryTask#login_mode}
        /// </remarks>
        [JsiiProperty(name: "loginMode", typeJson: "{\"primitive\":\"string\"}")]
        public string LoginMode
        {
            get;
            set;
        }
    }
}
