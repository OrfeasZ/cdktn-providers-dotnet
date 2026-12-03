using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerGroup
{
    [JsiiInterface(nativeType: typeof(IContainerGroupInitContainerVolumeGitRepo), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupInitContainerVolumeGitRepo")]
    public interface IContainerGroupInitContainerVolumeGitRepo
    {
        /// <summary>The Git repository to be cloned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#url ContainerGroup#url}
        /// </remarks>
        [JsiiProperty(name: "url", typeJson: "{\"primitive\":\"string\"}")]
        string Url
        {
            get;
        }

        /// <summary>The directory into which the repository should be cloned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#directory ContainerGroup#directory}
        /// </remarks>
        [JsiiProperty(name: "directory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Directory
        {
            get
            {
                return null;
            }
        }

        /// <summary>The commit hash of the revision to be cloned. If unspecified, the HEAD revision is cloned.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#revision ContainerGroup#revision}
        /// </remarks>
        [JsiiProperty(name: "revision", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Revision
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerGroupInitContainerVolumeGitRepo), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupInitContainerVolumeGitRepo")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerGroup.IContainerGroupInitContainerVolumeGitRepo
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Git repository to be cloned.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#url ContainerGroup#url}
            /// </remarks>
            [JsiiProperty(name: "url", typeJson: "{\"primitive\":\"string\"}")]
            public string Url
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The directory into which the repository should be cloned.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#directory ContainerGroup#directory}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "directory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Directory
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The commit hash of the revision to be cloned. If unspecified, the HEAD revision is cloned.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#revision ContainerGroup#revision}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "revision", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Revision
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
