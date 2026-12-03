using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudService
{
    [JsiiInterface(nativeType: typeof(ISpringCloudServiceNetwork), fullyQualifiedName: "azurerm.springCloudService.SpringCloudServiceNetwork")]
    public interface ISpringCloudServiceNetwork
    {
        /// <summary>The ID of the Subnet which should host the Spring Boot Applications deployed in this Spring Cloud Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#app_subnet_id SpringCloudService#app_subnet_id}
        /// </remarks>
        [JsiiProperty(name: "appSubnetId", typeJson: "{\"primitive\":\"string\"}")]
        string AppSubnetId
        {
            get;
        }

        /// <summary>A list of (at least 3) CIDR ranges (at least /16) which are used to host the Spring Cloud infrastructure, which must not overlap with any existing CIDR ranges in the Subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#cidr_ranges SpringCloudService#cidr_ranges}
        /// </remarks>
        [JsiiProperty(name: "cidrRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] CidrRanges
        {
            get;
        }

        /// <summary>The ID of the Subnet where the Service Runtime components of the Spring Cloud Service will exist.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#service_runtime_subnet_id SpringCloudService#service_runtime_subnet_id}
        /// </remarks>
        [JsiiProperty(name: "serviceRuntimeSubnetId", typeJson: "{\"primitive\":\"string\"}")]
        string ServiceRuntimeSubnetId
        {
            get;
        }

        /// <summary>The name of the Resource Group containing network resources of Azure Spring Cloud Apps.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#app_network_resource_group SpringCloudService#app_network_resource_group}
        /// </remarks>
        [JsiiProperty(name: "appNetworkResourceGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AppNetworkResourceGroup
        {
            get
            {
                return null;
            }
        }

        /// <summary>The egress traffic type of the Spring Cloud Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#outbound_type SpringCloudService#outbound_type}
        /// </remarks>
        [JsiiProperty(name: "outboundType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OutboundType
        {
            get
            {
                return null;
            }
        }

        /// <summary>Ingress read time out in seconds.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#read_timeout_seconds SpringCloudService#read_timeout_seconds}
        /// </remarks>
        [JsiiProperty(name: "readTimeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? ReadTimeoutSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the Resource Group containing network resources of Azure Spring Cloud Service Runtime.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#service_runtime_network_resource_group SpringCloudService#service_runtime_network_resource_group}
        /// </remarks>
        [JsiiProperty(name: "serviceRuntimeNetworkResourceGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ServiceRuntimeNetworkResourceGroup
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISpringCloudServiceNetwork), fullyQualifiedName: "azurerm.springCloudService.SpringCloudServiceNetwork")]
        internal sealed class _Proxy : DeputyBase, azurerm.SpringCloudService.ISpringCloudServiceNetwork
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Subnet which should host the Spring Boot Applications deployed in this Spring Cloud Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#app_subnet_id SpringCloudService#app_subnet_id}
            /// </remarks>
            [JsiiProperty(name: "appSubnetId", typeJson: "{\"primitive\":\"string\"}")]
            public string AppSubnetId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of (at least 3) CIDR ranges (at least /16) which are used to host the Spring Cloud infrastructure, which must not overlap with any existing CIDR ranges in the Subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#cidr_ranges SpringCloudService#cidr_ranges}
            /// </remarks>
            [JsiiProperty(name: "cidrRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] CidrRanges
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The ID of the Subnet where the Service Runtime components of the Spring Cloud Service will exist.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#service_runtime_subnet_id SpringCloudService#service_runtime_subnet_id}
            /// </remarks>
            [JsiiProperty(name: "serviceRuntimeSubnetId", typeJson: "{\"primitive\":\"string\"}")]
            public string ServiceRuntimeSubnetId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the Resource Group containing network resources of Azure Spring Cloud Apps.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#app_network_resource_group SpringCloudService#app_network_resource_group}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "appNetworkResourceGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AppNetworkResourceGroup
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The egress traffic type of the Spring Cloud Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#outbound_type SpringCloudService#outbound_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "outboundType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OutboundType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Ingress read time out in seconds.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#read_timeout_seconds SpringCloudService#read_timeout_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "readTimeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? ReadTimeoutSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The name of the Resource Group containing network resources of Azure Spring Cloud Service Runtime.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_service#service_runtime_network_resource_group SpringCloudService#service_runtime_network_resource_group}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "serviceRuntimeNetworkResourceGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ServiceRuntimeNetworkResourceGroup
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
