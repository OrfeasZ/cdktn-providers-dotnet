using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerRegistryTask.ContainerRegistryTaskRegistryCredentialCustom")]
    public class ContainerRegistryTaskRegistryCredentialCustom : azurerm.ContainerRegistryTask.IContainerRegistryTaskRegistryCredentialCustom
    {
        /// <summary>The login server of the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#login_server ContainerRegistryTask#login_server}
        /// </remarks>
        [JsiiProperty(name: "loginServer", typeJson: "{\"primitive\":\"string\"}")]
        public string LoginServer
        {
            get;
            set;
        }

        /// <summary>The Managed Identity assigned to this custom credential.</summary>
        /// <remarks>
        /// For User Assigned Identity, the value is the client ID of the identity. For System Assigned Identity, the value is <c>[system]</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#identity ContainerRegistryTask#identity}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "identity", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Identity
        {
            get;
            set;
        }

        /// <summary>The password for logging into the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#password ContainerRegistryTask#password}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Password
        {
            get;
            set;
        }

        /// <summary>The username for logging into the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#username ContainerRegistryTask#username}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Username
        {
            get;
            set;
        }
    }
}
