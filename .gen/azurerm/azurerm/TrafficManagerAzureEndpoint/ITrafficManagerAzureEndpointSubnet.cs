using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerAzureEndpoint
{
    [JsiiInterface(nativeType: typeof(ITrafficManagerAzureEndpointSubnet), fullyQualifiedName: "azurerm.trafficManagerAzureEndpoint.TrafficManagerAzureEndpointSubnet")]
    public interface ITrafficManagerAzureEndpointSubnet
    {
        /// <summary>The first IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#first TrafficManagerAzureEndpoint#first}
        /// </remarks>
        [JsiiProperty(name: "first", typeJson: "{\"primitive\":\"string\"}")]
        string First
        {
            get;
        }

        /// <summary>The last IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#last TrafficManagerAzureEndpoint#last}
        /// </remarks>
        [JsiiProperty(name: "last", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Last
        {
            get
            {
                return null;
            }
        }

        /// <summary>The block size (number of leading bits in the subnet mask).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#scope TrafficManagerAzureEndpoint#scope}
        /// </remarks>
        [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Scope
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ITrafficManagerAzureEndpointSubnet), fullyQualifiedName: "azurerm.trafficManagerAzureEndpoint.TrafficManagerAzureEndpointSubnet")]
        internal sealed class _Proxy : DeputyBase, azurerm.TrafficManagerAzureEndpoint.ITrafficManagerAzureEndpointSubnet
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The first IP Address in this subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#first TrafficManagerAzureEndpoint#first}
            /// </remarks>
            [JsiiProperty(name: "first", typeJson: "{\"primitive\":\"string\"}")]
            public string First
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The last IP Address in this subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#last TrafficManagerAzureEndpoint#last}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "last", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Last
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The block size (number of leading bits in the subnet mask).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_azure_endpoint#scope TrafficManagerAzureEndpoint#scope}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Scope
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
