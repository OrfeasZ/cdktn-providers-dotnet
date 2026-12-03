using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskSourceTriggerAuthentication), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskSourceTriggerAuthentication")]
    public interface IContainerRegistryTaskSourceTriggerAuthentication
    {
        /// <summary>The access token used to access the source control provider.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#token ContainerRegistryTask#token}
        /// </remarks>
        [JsiiProperty(name: "token", typeJson: "{\"primitive\":\"string\"}")]
        string Token
        {
            get;
        }

        /// <summary>The type of the token.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#token_type ContainerRegistryTask#token_type}
        /// </remarks>
        [JsiiProperty(name: "tokenType", typeJson: "{\"primitive\":\"string\"}")]
        string TokenType
        {
            get;
        }

        /// <summary>Time in seconds that the token remains valid.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#expire_in_seconds ContainerRegistryTask#expire_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "expireInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ExpireInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The refresh token used to refresh the access token.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#refresh_token ContainerRegistryTask#refresh_token}
        /// </remarks>
        [JsiiProperty(name: "refreshToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RefreshToken
        {
            get
            {
                return null;
            }
        }

        /// <summary>The scope of the access token.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#scope ContainerRegistryTask#scope}
        /// </remarks>
        [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Scope
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskSourceTriggerAuthentication), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskSourceTriggerAuthentication")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskSourceTriggerAuthentication
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The access token used to access the source control provider.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#token ContainerRegistryTask#token}
            /// </remarks>
            [JsiiProperty(name: "token", typeJson: "{\"primitive\":\"string\"}")]
            public string Token
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of the token.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#token_type ContainerRegistryTask#token_type}
            /// </remarks>
            [JsiiProperty(name: "tokenType", typeJson: "{\"primitive\":\"string\"}")]
            public string TokenType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Time in seconds that the token remains valid.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#expire_in_seconds ContainerRegistryTask#expire_in_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expireInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ExpireInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The refresh token used to refresh the access token.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#refresh_token ContainerRegistryTask#refresh_token}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "refreshToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RefreshToken
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The scope of the access token.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#scope ContainerRegistryTask#scope}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Scope
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
