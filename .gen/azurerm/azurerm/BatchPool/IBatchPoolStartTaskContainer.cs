using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolStartTaskContainer), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskContainer")]
    public interface IBatchPoolStartTaskContainer
    {
        /// <summary>The image to use to create the container in which the task will run.</summary>
        /// <remarks>
        /// This is the full image reference, as would be specified to <c>docker pull</c>. If no tag is provided as part of the image name, the tag <c>:latest</c> is used as a default.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#image_name BatchPool#image_name}
        /// </remarks>
        [JsiiProperty(name: "imageName", typeJson: "{\"primitive\":\"string\"}")]
        string ImageName
        {
            get;
        }

        /// <summary>registry block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#registry BatchPool#registry}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolStartTaskContainerRegistry" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "registry", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolStartTaskContainerRegistry\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Registry
        {
            get
            {
                return null;
            }
        }

        /// <summary>Additional options to the container create command.</summary>
        /// <remarks>
        /// These additional options are supplied as arguments to the "docker create" command, in addition to those controlled by the Batch Service.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#run_options BatchPool#run_options}
        /// </remarks>
        [JsiiProperty(name: "runOptions", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RunOptions
        {
            get
            {
                return null;
            }
        }

        /// <summary>A flag to indicate where the container task working directory is.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#working_directory BatchPool#working_directory}
        /// </remarks>
        [JsiiProperty(name: "workingDirectory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? WorkingDirectory
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolStartTaskContainer), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskContainer")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolStartTaskContainer
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The image to use to create the container in which the task will run.</summary>
            /// <remarks>
            /// This is the full image reference, as would be specified to <c>docker pull</c>. If no tag is provided as part of the image name, the tag <c>:latest</c> is used as a default.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#image_name BatchPool#image_name}
            /// </remarks>
            [JsiiProperty(name: "imageName", typeJson: "{\"primitive\":\"string\"}")]
            public string ImageName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>registry block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#registry BatchPool#registry}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolStartTaskContainerRegistry" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "registry", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolStartTaskContainerRegistry\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Registry
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Additional options to the container create command.</summary>
            /// <remarks>
            /// These additional options are supplied as arguments to the "docker create" command, in addition to those controlled by the Batch Service.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#run_options BatchPool#run_options}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "runOptions", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RunOptions
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A flag to indicate where the container task working directory is.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#working_directory BatchPool#working_directory}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "workingDirectory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? WorkingDirectory
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
