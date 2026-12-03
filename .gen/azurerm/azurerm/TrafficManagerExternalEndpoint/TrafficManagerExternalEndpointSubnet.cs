using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerExternalEndpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.trafficManagerExternalEndpoint.TrafficManagerExternalEndpointSubnet")]
    public class TrafficManagerExternalEndpointSubnet : azurerm.TrafficManagerExternalEndpoint.ITrafficManagerExternalEndpointSubnet
    {
        /// <summary>The first IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_external_endpoint#first TrafficManagerExternalEndpoint#first}
        /// </remarks>
        [JsiiProperty(name: "first", typeJson: "{\"primitive\":\"string\"}")]
        public string First
        {
            get;
            set;
        }

        /// <summary>The last IP Address in this subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_external_endpoint#last TrafficManagerExternalEndpoint#last}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "last", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Last
        {
            get;
            set;
        }

        /// <summary>The block size (number of leading bits in the subnet mask).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_external_endpoint#scope TrafficManagerExternalEndpoint#scope}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Scope
        {
            get;
            set;
        }
    }
}
