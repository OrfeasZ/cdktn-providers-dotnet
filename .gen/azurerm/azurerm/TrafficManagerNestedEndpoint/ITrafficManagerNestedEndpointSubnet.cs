using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerNestedEndpoint
{
    [JsiiInterface(nativeType: typeof(ITrafficManagerNestedEndpointSubnet), fullyQualifiedName: "azurerm.trafficManagerNestedEndpoint.TrafficManagerNestedEndpointSubnet")]
    public interface ITrafficManagerNestedEndpointSubnet
    {
        /// <summary>The first IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#first TrafficManagerNestedEndpoint#first}
        /// </remarks>
        [JsiiProperty(name: "first", typeJson: "{\"primitive\":\"string\"}")]
        string First
        {
            get;
        }

        /// <summary>The last IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#last TrafficManagerNestedEndpoint#last}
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
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#scope TrafficManagerNestedEndpoint#scope}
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

        [JsiiTypeProxy(nativeType: typeof(ITrafficManagerNestedEndpointSubnet), fullyQualifiedName: "azurerm.trafficManagerNestedEndpoint.TrafficManagerNestedEndpointSubnet")]
        internal sealed class _Proxy : DeputyBase, azurerm.TrafficManagerNestedEndpoint.ITrafficManagerNestedEndpointSubnet
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The first IP Address in this subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#first TrafficManagerNestedEndpoint#first}
            /// </remarks>
            [JsiiProperty(name: "first", typeJson: "{\"primitive\":\"string\"}")]
            public string First
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The last IP Address in this subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#last TrafficManagerNestedEndpoint#last}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "last", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Last
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The block size (number of leading bits in the subnet mask).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#scope TrafficManagerNestedEndpoint#scope}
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
