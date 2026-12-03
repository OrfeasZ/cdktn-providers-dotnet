using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskRegistryCredentialCustom), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskRegistryCredentialCustom")]
    public interface IContainerRegistryTaskRegistryCredentialCustom
    {
        /// <summary>The login server of the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#login_server ContainerRegistryTask#login_server}
        /// </remarks>
        [JsiiProperty(name: "loginServer", typeJson: "{\"primitive\":\"string\"}")]
        string LoginServer
        {
            get;
        }

        /// <summary>The Managed Identity assigned to this custom credential.</summary>
        /// <remarks>
        /// For User Assigned Identity, the value is the client ID of the identity. For System Assigned Identity, the value is <c>[system]</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#identity ContainerRegistryTask#identity}
        /// </remarks>
        [JsiiProperty(name: "identity", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Identity
        {
            get
            {
                return null;
            }
        }

        /// <summary>The password for logging into the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#password ContainerRegistryTask#password}
        /// </remarks>
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Password
        {
            get
            {
                return null;
            }
        }

        /// <summary>The username for logging into the custom Container Registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#username ContainerRegistryTask#username}
        /// </remarks>
        [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Username
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskRegistryCredentialCustom), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskRegistryCredentialCustom")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskRegistryCredentialCustom
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The login server of the custom Container Registry.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#login_server ContainerRegistryTask#login_server}
            /// </remarks>
            [JsiiProperty(name: "loginServer", typeJson: "{\"primitive\":\"string\"}")]
            public string LoginServer
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The password for logging into the custom Container Registry.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#password ContainerRegistryTask#password}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Password
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The username for logging into the custom Container Registry.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#username ContainerRegistryTask#username}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "username", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Username
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
