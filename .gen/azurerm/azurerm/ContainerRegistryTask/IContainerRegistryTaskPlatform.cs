using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskPlatform), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskPlatform")]
    public interface IContainerRegistryTaskPlatform
    {
        /// <summary>The operating system type required for the task.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#os ContainerRegistryTask#os}
        /// </remarks>
        [JsiiProperty(name: "os", typeJson: "{\"primitive\":\"string\"}")]
        string Os
        {
            get;
        }

        /// <summary>The OS architecture.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#architecture ContainerRegistryTask#architecture}
        /// </remarks>
        [JsiiProperty(name: "architecture", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Architecture
        {
            get
            {
                return null;
            }
        }

        /// <summary>The variant of the CPU.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#variant ContainerRegistryTask#variant}
        /// </remarks>
        [JsiiProperty(name: "variant", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Variant
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskPlatform), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskPlatform")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskPlatform
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The operating system type required for the task.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#os ContainerRegistryTask#os}
            /// </remarks>
            [JsiiProperty(name: "os", typeJson: "{\"primitive\":\"string\"}")]
            public string Os
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The OS architecture.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#architecture ContainerRegistryTask#architecture}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "architecture", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Architecture
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The variant of the CPU.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#variant ContainerRegistryTask#variant}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "variant", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Variant
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
