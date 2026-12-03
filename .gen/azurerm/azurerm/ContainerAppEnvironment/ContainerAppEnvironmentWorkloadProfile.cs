using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerAppEnvironment
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerAppEnvironment.ContainerAppEnvironmentWorkloadProfile")]
    public class ContainerAppEnvironmentWorkloadProfile : azurerm.ContainerAppEnvironment.IContainerAppEnvironmentWorkloadProfile
    {
        /// <summary>The name of the workload profile.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#name ContainerAppEnvironment#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>Workload profile type for the workloads to run on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#workload_profile_type ContainerAppEnvironment#workload_profile_type}
        /// </remarks>
        [JsiiProperty(name: "workloadProfileType", typeJson: "{\"primitive\":\"string\"}")]
        public string WorkloadProfileType
        {
            get;
            set;
        }

        /// <summary>The maximum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#maximum_count ContainerAppEnvironment#maximum_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaximumCount
        {
            get;
            set;
        }

        /// <summary>The minimum number of instances of workload profile that can be deployed in the Container App Environment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app_environment#minimum_count ContainerAppEnvironment#minimum_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MinimumCount
        {
            get;
            set;
        }
    }
}
