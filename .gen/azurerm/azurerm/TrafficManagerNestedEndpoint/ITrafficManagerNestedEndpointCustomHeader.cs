using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerNestedEndpoint
{
    [JsiiInterface(nativeType: typeof(ITrafficManagerNestedEndpointCustomHeader), fullyQualifiedName: "azurerm.trafficManagerNestedEndpoint.TrafficManagerNestedEndpointCustomHeader")]
    public interface ITrafficManagerNestedEndpointCustomHeader
    {
        /// <summary>The name of the custom header.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#name TrafficManagerNestedEndpoint#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The value of custom header. Applicable for HTTP and HTTPS protocol.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#value TrafficManagerNestedEndpoint#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
        string Value
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ITrafficManagerNestedEndpointCustomHeader), fullyQualifiedName: "azurerm.trafficManagerNestedEndpoint.TrafficManagerNestedEndpointCustomHeader")]
        internal sealed class _Proxy : DeputyBase, azurerm.TrafficManagerNestedEndpoint.ITrafficManagerNestedEndpointCustomHeader
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the custom header.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#name TrafficManagerNestedEndpoint#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The value of custom header. Applicable for HTTP and HTTPS protocol.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_nested_endpoint#value TrafficManagerNestedEndpoint#value}
            /// </remarks>
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}")]
            public string Value
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
