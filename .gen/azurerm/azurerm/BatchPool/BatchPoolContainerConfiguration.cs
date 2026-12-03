using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolContainerConfiguration")]
    public class BatchPoolContainerConfiguration : azurerm.BatchPool.IBatchPoolContainerConfiguration
    {
        /// <summary>A list of container image names to use, as would be specified by `docker pull`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#container_image_names BatchPool#container_image_names}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "containerImageNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ContainerImageNames
        {
            get;
            set;
        }

        private object? _containerRegistries;

        /// <summary>Additional container registries from which container images can be pulled by the pool's VMs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#container_registries BatchPool#container_registries}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolContainerConfigurationContainerRegistries" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "containerRegistries", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolContainerConfigurationContainerRegistries\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? ContainerRegistries
        {
            get => _containerRegistries;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.BatchPool.IBatchPoolContainerConfigurationContainerRegistries[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.BatchPool.IBatchPoolContainerConfigurationContainerRegistries).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _containerRegistries = value;
            }
        }

        /// <summary>The type of container configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#type BatchPool#type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Type
        {
            get;
            set;
        }
    }
}
