using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskDockerStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskDockerStep")]
    public interface IContainerRegistryTaskDockerStep
    {
        /// <summary>The token (Git PAT or SAS token of Storage Account blob) associated with the context for this step.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_access_token ContainerRegistryTask#context_access_token}
        /// </remarks>
        [JsiiProperty(name: "contextAccessToken", typeJson: "{\"primitive\":\"string\"}")]
        string ContextAccessToken
        {
            get;
        }

        /// <summary>The URL (absolute or relative) of the source context for this step.</summary>
        /// <remarks>
        /// If the context is a URL you can reference a specific branch or folder via <c>#branch:folder</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_path ContainerRegistryTask#context_path}
        /// </remarks>
        [JsiiProperty(name: "contextPath", typeJson: "{\"primitive\":\"string\"}")]
        string ContextPath
        {
            get;
        }

        /// <summary>The Dockerfile path relative to the source context.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#dockerfile_path ContainerRegistryTask#dockerfile_path}
        /// </remarks>
        [JsiiProperty(name: "dockerfilePath", typeJson: "{\"primitive\":\"string\"}")]
        string DockerfilePath
        {
            get;
        }

        /// <summary>A map of arguments to be used when executing this step.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#arguments ContainerRegistryTask#arguments}
        /// </remarks>
        [JsiiProperty(name: "arguments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Arguments
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether the image cache should be enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#cache_enabled ContainerRegistryTask#cache_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "cacheEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? CacheEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of fully qualified image names including the repository and tag.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#image_names ContainerRegistryTask#image_names}
        /// </remarks>
        [JsiiProperty(name: "imageNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ImageNames
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether the image built should be pushed to the registry.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#push_enabled ContainerRegistryTask#push_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "pushEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PushEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A map of *secret* arguments to be used when executing this step.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#secret_arguments ContainerRegistryTask#secret_arguments}
        /// </remarks>
        [JsiiProperty(name: "secretArguments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? SecretArguments
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the target build stage for the docker build.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#target ContainerRegistryTask#target}
        /// </remarks>
        [JsiiProperty(name: "target", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Target
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskDockerStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskDockerStep")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskDockerStep
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The token (Git PAT or SAS token of Storage Account blob) associated with the context for this step.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_access_token ContainerRegistryTask#context_access_token}
            /// </remarks>
            [JsiiProperty(name: "contextAccessToken", typeJson: "{\"primitive\":\"string\"}")]
            public string ContextAccessToken
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The URL (absolute or relative) of the source context for this step.</summary>
            /// <remarks>
            /// If the context is a URL you can reference a specific branch or folder via <c>#branch:folder</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_path ContainerRegistryTask#context_path}
            /// </remarks>
            [JsiiProperty(name: "contextPath", typeJson: "{\"primitive\":\"string\"}")]
            public string ContextPath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Dockerfile path relative to the source context.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#dockerfile_path ContainerRegistryTask#dockerfile_path}
            /// </remarks>
            [JsiiProperty(name: "dockerfilePath", typeJson: "{\"primitive\":\"string\"}")]
            public string DockerfilePath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A map of arguments to be used when executing this step.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#arguments ContainerRegistryTask#arguments}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "arguments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Arguments
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>Whether the image cache should be enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#cache_enabled ContainerRegistryTask#cache_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? CacheEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A list of fully qualified image names including the repository and tag.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#image_names ContainerRegistryTask#image_names}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "imageNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ImageNames
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Whether the image built should be pushed to the registry.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#push_enabled ContainerRegistryTask#push_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "pushEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? PushEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A map of *secret* arguments to be used when executing this step.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#secret_arguments ContainerRegistryTask#secret_arguments}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "secretArguments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? SecretArguments
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The name of the target build stage for the docker build.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#target ContainerRegistryTask#target}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "target", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Target
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
