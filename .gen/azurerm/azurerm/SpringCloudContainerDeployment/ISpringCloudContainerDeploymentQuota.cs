using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudContainerDeployment
{
    [JsiiInterface(nativeType: typeof(ISpringCloudContainerDeploymentQuota), fullyQualifiedName: "azurerm.springCloudContainerDeployment.SpringCloudContainerDeploymentQuota")]
    public interface ISpringCloudContainerDeploymentQuota
    {
        /// <summary>The required CPU of the Spring Cloud Deployment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_container_deployment#cpu SpringCloudContainerDeployment#cpu}
        /// </remarks>
        [JsiiProperty(name: "cpu", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Cpu
        {
            get
            {
                return null;
            }
        }

        /// <summary>The required memory size of the Spring Cloud Deployment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_container_deployment#memory SpringCloudContainerDeployment#memory}
        /// </remarks>
        [JsiiProperty(name: "memory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Memory
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISpringCloudContainerDeploymentQuota), fullyQualifiedName: "azurerm.springCloudContainerDeployment.SpringCloudContainerDeploymentQuota")]
        internal sealed class _Proxy : DeputyBase, azurerm.SpringCloudContainerDeployment.ISpringCloudContainerDeploymentQuota
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The required CPU of the Spring Cloud Deployment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_container_deployment#cpu SpringCloudContainerDeployment#cpu}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cpu", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Cpu
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The required memory size of the Spring Cloud Deployment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_container_deployment#memory SpringCloudContainerDeployment#memory}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "memory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Memory
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
