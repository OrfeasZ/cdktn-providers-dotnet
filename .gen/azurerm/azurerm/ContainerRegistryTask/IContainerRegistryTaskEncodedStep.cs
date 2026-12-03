using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTask
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTaskEncodedStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskEncodedStep")]
    public interface IContainerRegistryTaskEncodedStep
    {
        /// <summary>The (optionally base64 encoded) content of the build template.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#task_content ContainerRegistryTask#task_content}
        /// </remarks>
        [JsiiProperty(name: "taskContent", typeJson: "{\"primitive\":\"string\"}")]
        string TaskContent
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

        /// <summary>The (optionally base64 encoded) content of the build parameters.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#value_content ContainerRegistryTask#value_content}
        /// </remarks>
        [JsiiProperty(name: "valueContent", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ValueContent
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

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTaskEncodedStep), fullyQualifiedName: "azurerm.containerRegistryTask.ContainerRegistryTaskEncodedStep")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTask.IContainerRegistryTaskEncodedStep
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The (optionally base64 encoded) content of the build template.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#task_content ContainerRegistryTask#task_content}
            /// </remarks>
            [JsiiProperty(name: "taskContent", typeJson: "{\"primitive\":\"string\"}")]
            public string TaskContent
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

            /// <summary>The (optionally base64 encoded) content of the build parameters.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_task#value_content ContainerRegistryTask#value_content}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "valueContent", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ValueContent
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
