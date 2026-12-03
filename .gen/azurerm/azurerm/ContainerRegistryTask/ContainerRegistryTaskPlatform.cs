using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerRegistryTask.ContainerRegistryTaskPlatform")]
    public class ContainerRegistryTaskPlatform : azurerm.ContainerRegistryTask.IContainerRegistryTaskPlatform
    {
        /// <summary>The operating system type required for the task.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#os ContainerRegistryTask#os}
        /// </remarks>
        [JsiiProperty(name: "os", typeJson: "{\"primitive\":\"string\"}")]
        public string Os
        {
            get;
            set;
        }

        /// <summary>The OS architecture.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#architecture ContainerRegistryTask#architecture}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "architecture", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Architecture
        {
            get;
            set;
        }

        /// <summary>The variant of the CPU.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#variant ContainerRegistryTask#variant}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "variant", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Variant
        {
            get;
            set;
        }
    }
}
