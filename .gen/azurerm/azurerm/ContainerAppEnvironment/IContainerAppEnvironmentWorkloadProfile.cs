using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerAppEnvironment
{
    [JsiiInterface(nativeType: typeof(IContainerAppEnvironmentWorkloadProfile), fullyQualifiedName: "azurerm.containerAppEnvironment.ContainerAppEnvironmentWorkloadProfile")]
    public interface IContainerAppEnvironmentWorkloadProfile
    {
        /// <summary>The name of the workload profile.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#name ContainerAppEnvironment#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Workload profile type for the workloads to run on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#workload_profile_type ContainerAppEnvironment#workload_profile_type}
        /// </remarks>
        [JsiiProperty(name: "workloadProfileType", typeJson: "{\"primitive\":\"string\"}")]
        string WorkloadProfileType
        {
            get;
        }

        /// <summary>The maximum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#maximum_count ContainerAppEnvironment#maximum_count}
        /// </remarks>
        [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaximumCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#minimum_count ContainerAppEnvironment#minimum_count}
        /// </remarks>
        [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MinimumCount
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerAppEnvironmentWorkloadProfile), fullyQualifiedName: "azurerm.containerAppEnvironment.ContainerAppEnvironmentWorkloadProfile")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerAppEnvironment.IContainerAppEnvironmentWorkloadProfile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the workload profile.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#name ContainerAppEnvironment#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Workload profile type for the workloads to run on.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#workload_profile_type ContainerAppEnvironment#workload_profile_type}
            /// </remarks>
            [JsiiProperty(name: "workloadProfileType", typeJson: "{\"primitive\":\"string\"}")]
            public string WorkloadProfileType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The maximum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#maximum_count ContainerAppEnvironment#maximum_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaximumCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The minimum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#minimum_count ContainerAppEnvironment#minimum_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MinimumCount
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
