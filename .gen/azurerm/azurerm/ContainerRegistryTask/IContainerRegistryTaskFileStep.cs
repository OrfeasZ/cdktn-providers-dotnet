using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskFileStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskFileStep")]
    public interface IContainerRegistryTaskFileStep
    {
        /// <summary>The task template file path relative to the source context.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#task_file_path ContainerRegistryTask#task_file_path}
        /// </remarks>
        [JsiiProperty(name: "taskFilePath", typeJson: "{\"primitive\":\"string\"}")]
        string TaskFilePath
        {
            get;
        }

        /// <summary>The token (Git PAT or SAS token of Storage Account blob) associated with the context for this step.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_access_token ContainerRegistryTask#context_access_token}
        /// </remarks>
        [JsiiProperty(name: "contextAccessToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ContextAccessToken
        {
            get
            {
                return null;
            }
        }

        /// <summary>The URL (absolute or relative) of the source context for this step.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_path ContainerRegistryTask#context_path}
        /// </remarks>
        [JsiiProperty(name: "contextPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ContextPath
        {
            get
            {
                return null;
            }
        }

        /// <summary>A map of secret values that can be passed when running a task.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#secret_values ContainerRegistryTask#secret_values}
        /// </remarks>
        [JsiiProperty(name: "secretValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? SecretValues
        {
            get
            {
                return null;
            }
        }

        /// <summary>The parameters file path relative to the source context.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#value_file_path ContainerRegistryTask#value_file_path}
        /// </remarks>
        [JsiiProperty(name: "valueFilePath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ValueFilePath
        {
            get
            {
                return null;
            }
        }

        /// <summary>A map of values that can be passed when running a task.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#values ContainerRegistryTask#values}
        /// </remarks>
        [JsiiProperty(name: "values", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Values
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskFileStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskFileStep")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskFileStep
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The task template file path relative to the source context.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#task_file_path ContainerRegistryTask#task_file_path}
            /// </remarks>
            [JsiiProperty(name: "taskFilePath", typeJson: "{\"primitive\":\"string\"}")]
            public string TaskFilePath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The token (Git PAT or SAS token of Storage Account blob) associated with the context for this step.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_access_token ContainerRegistryTask#context_access_token}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "contextAccessToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ContextAccessToken
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The URL (absolute or relative) of the source context for this step.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#context_path ContainerRegistryTask#context_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "contextPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ContextPath
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A map of secret values that can be passed when running a task.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#secret_values ContainerRegistryTask#secret_values}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "secretValues", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? SecretValues
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The parameters file path relative to the source context.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#value_file_path ContainerRegistryTask#value_file_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "valueFilePath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ValueFilePath
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A map of values that can be passed when running a task.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#values ContainerRegistryTask#values}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "values", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Values
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }
        }
    }
}
