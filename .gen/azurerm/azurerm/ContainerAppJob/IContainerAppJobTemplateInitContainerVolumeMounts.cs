using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerAppJob
{
    [JsiiInterface(nativeType: typeof(IContainerAppJobTemplateInitContainerVolumeMounts), fullyQualifiedName: "azurerm.containerAppJob.ContainerAppJobTemplateInitContainerVolumeMounts")]
    public interface IContainerAppJobTemplateInitContainerVolumeMounts
    {
        /// <summary>The name of the volume to mount.</summary>
        /// <remarks>
        /// This must match the name of a volume defined in the <c>volume</c> block.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#name ContainerAppJob#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The path within the container at which the volume should be mounted. Must not contain `:`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#path ContainerAppJob#path}
        /// </remarks>
        [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
        string Path
        {
            get;
        }

        /// <summary>The sub path of the volume to be mounted in the container.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#sub_path ContainerAppJob#sub_path}
        /// </remarks>
        [JsiiProperty(name: "subPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SubPath
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerAppJobTemplateInitContainerVolumeMounts), fullyQualifiedName: "azurerm.containerAppJob.ContainerAppJobTemplateInitContainerVolumeMounts")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerAppJob.IContainerAppJobTemplateInitContainerVolumeMounts
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the volume to mount.</summary>
            /// <remarks>
            /// This must match the name of a volume defined in the <c>volume</c> block.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#name ContainerAppJob#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The path within the container at which the volume should be mounted. Must not contain `:`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#path ContainerAppJob#path}
            /// </remarks>
            [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
            public string Path
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The sub path of the volume to be mounted in the container.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_job#sub_path ContainerAppJob#sub_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SubPath
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
